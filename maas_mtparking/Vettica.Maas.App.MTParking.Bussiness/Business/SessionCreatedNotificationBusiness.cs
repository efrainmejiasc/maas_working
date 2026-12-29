using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Request;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using static Vettica.Maas.App.MTParking.Common.Application.EnumCommon;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class SessionCreatedNotificationBusiness : ISessionCreatedNotificationBusiness
    {
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IRetrieveNameAllyApiKey _retrieveNameAllyApiKey;
        private readonly ICreateDeferredPaymentBusiness _createDeferredPaymentBusiness;
        private readonly ISessionNotificationsRequestBusiness _sessionNotificationsRequestBusiness;
        private readonly IOptions<MTBusinessVariablesSettings> _mtBusinessVariablesSettings;
        private readonly BackGroundWorkerBusiness _bgwSendNotificationPaymentBusiness;
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);


        public SessionCreatedNotificationBusiness(IMapper mapper,
                                                  IHttpContextAccessor httpContextAccessor,
                                                  IAplicationRepository aplicationRepository,
                                                  IRetrieveNameAllyApiKey retrieveNameAllyApiKey,
                                                  IOptions<MTBusinessVariablesSettings> mtBusinessVariablesSettings,
                                                  ICreateDeferredPaymentBusiness createDeferredPaymentBusiness,
                                                  ISessionNotificationsRequestBusiness sessionNotificationsRequestBusiness,
                                                  BackGroundWorkerBusiness bgwSendNotificationPaymentBusiness)
        {
            this._mapper = mapper;
            this._httpContextAccessor = httpContextAccessor;
            this._aplicationRepository = aplicationRepository;
            this._retrieveNameAllyApiKey = retrieveNameAllyApiKey;
            this._mtBusinessVariablesSettings = mtBusinessVariablesSettings;
            this._createDeferredPaymentBusiness = createDeferredPaymentBusiness;
            this._sessionNotificationsRequestBusiness = sessionNotificationsRequestBusiness;
            this._bgwSendNotificationPaymentBusiness = bgwSendNotificationPaymentBusiness;
        }

        public async Task<CommonPropertyResponseDto> SessionCreatedNotificationBusinessAsync(SessionCreatedNotificationRequestDto model)
        {
            await _semaphore.WaitAsync();

            try
            {
                var api_key = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var ally = this._retrieveNameAllyApiKey.GetApiKeyNameAlly(api_key);

                var (response, modelUpdate, deferredPaymentResponse) = await ValidateAndCreateDeferredPayment(model, ally);

                if (response.httpCode != 200)
                    return response;

                await InsertMTParkingCreateSession(modelUpdate, deferredPaymentResponse, ally);
                await InsertMTParkingDeferredPayment(modelUpdate, deferredPaymentResponse, ally);

                return await SetCommonPropertyResponse(200, true);
            }
            finally 
            {               
                _semaphore.Release(); 
            }
        }

        #region METODOS_PRIVADOS

        private async Task<(CommonPropertyResponseDto response,
                            SessionCreatedNotificationRequestDto model,
                            PWCreateDeferredPaymentAppResponseDto deferredPaymentResponse)>
                                                                  ValidateAndCreateDeferredPayment(SessionCreatedNotificationRequestDto model,
                                                                                                   string ally)
        {
            Expression<Func<MTParkingCustomer, bool>> ei = e => e.LocalIdentifier == model.localIdentifier && e.Type == model.credentialType && e.Enabled;
            var objWithCredential = await this._aplicationRepository.GetFirstOrDefaultAsync(ei);
            if (objWithCredential == null)
                return (await SetCommonPropertyResponse(404, false, "The credential not registered"), model, null);

            Expression<Func<MTParkingCreateSession, bool>> ex = e => e.SessionId == model.sessionId && e.Ally == ally;
            var session = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            if (session != null)
                return (await SetCommonPropertyResponse(422, false, "The session has already been created"), model, null);

            Expression<Func<MTParkingCreateSession, bool>> y = e => e.LocalIdentifier == model.localIdentifier && e.CredentialType == model.credentialType && !e.EndedSession;
            var activeService = await this._aplicationRepository.GetFirstOrDefaultAsync(y);
            if (activeService != null)
                return (await SetCommonPropertyResponse(422, false, "Credentials with an active associated service"), model, null);

            // Calcular amount y surcharge
            if (model.amount == null || model.amount == 0)
                model.amount = await RetrieveDeferredAmount(model.placeName, model.placeId, ally);

            model.amount = (model.amount > 0) ? model.amount : Utilities.GenerateDeferredAmount();
            var amountSurchage = CommissionAmount(Convert.ToDecimal(model.amount));
            model.amount = Convert.ToDecimal(model.amount) + amountSurchage;
            model.placeName = string.IsNullOrEmpty(model.placeName) ? await RetrievePlaceName(model.placeId, ally) : model.placeName;

            // Crear deferred payment
            var requestDeferredPayment = SetCreateDeferredPayment(objWithCredential.CognitoUserId, model.amount.ToString());
            PWCreateDeferredPaymentAppResponseDto deferredPaymentResponse = await this._createDeferredPaymentBusiness.CreateDeferredPaymentBusinessAsync(requestDeferredPayment);
            if (deferredPaymentResponse == null)
            {
                SendSmsParkingAsync(model.placeName, model.localIdentifier);
                return (await SetCommonPropertyResponse(422, false, "The preauthorization could not be created."), model, null);
            }

            return (await SetCommonPropertyResponse(200, true), model, deferredPaymentResponse);
        }

        private async Task InsertMTParkingCreateSession(SessionCreatedNotificationRequestDto model,
                                                        PWCreateDeferredPaymentAppResponseDto deferredPaymentResponse,
                                                        string ally)
        {
            var sessionCreatedNotification = this._mapper.Map<MTParkingCreateSession>(model);
            sessionCreatedNotification.EndedSession = false;
            sessionCreatedNotification.CreateDate = Utilities.TimeColombia();
            sessionCreatedNotification.Ally = ally;
            sessionCreatedNotification.ActualStart = !string.IsNullOrEmpty(model.actualStart) ? Convert.ToDateTime(model.actualStart) : DateTime.Now;
            sessionCreatedNotification.MaasAppId = deferredPaymentResponse.data.maasAppId;
            sessionCreatedNotification.Amount = Math.Ceiling(Convert.ToDecimal(model.amount));

            await this._aplicationRepository.InsertAsync(sessionCreatedNotification);
        }

        private async Task InsertMTParkingDeferredPayment(SessionCreatedNotificationRequestDto model,
                                                          PWCreateDeferredPaymentAppResponseDto deferredPayment,
                                                          string ally)
        {
            var mtPaymentDeferred = new MTParkingDeferredPayment
            {
                SessionId = model.sessionId,
                Amount = Math.Ceiling(Convert.ToDecimal(deferredPayment.data.amount)),
                AmountDeferred = 0,
                MaasAppId = deferredPayment.data.maasAppId,
                OrderUuid = deferredPayment.data.order_uuid,
                TransactionId = deferredPayment.data.transactionId,
                PaymentStatus = SessionWorkFlow.PENDING_CONFIRMATION.ToString(),
                CreateDate = Utilities.TimeColombia(),
                CognitoUserId = deferredPayment.data.cognitoUserId,
                PwCustomerCardId = deferredPayment.data.pwCustomerCardId,
                Ally = ally
            };

            await this._aplicationRepository.InsertAsync(mtPaymentDeferred);
        }

        private async Task<CommonPropertyResponseDto> SetCommonPropertyResponse(int code, bool status, string message = "")
        {
            var result = new CommonPropertyResponseDto
            {
                httpCode = code,
                statusRequest = status,
                moreInformation = message
            };

            if (code != 200)
                await this._sessionNotificationsRequestBusiness.SessionNotificationsRequestBusinessAsync("SessionCreatedNotificationBusinessAsync", JsonConvert.SerializeObject(result));

            return result;
        }

        private PWCreateDeferredPaymentRequestAppDto SetCreateDeferredPayment(string cognitoUserId,
                                                                             string amount)
        {
            var deferredPayment = new PWCreateDeferredPaymentRequestAppDto
            {
                cognitoUserId = cognitoUserId,
                amount = amount,
            };
            return deferredPayment;
        }

        private int CommissionAmount(decimal amount)
        {
            return Utilities.CalcularComision(amount,
                                               this._mtBusinessVariablesSettings.Value.IntermediateAmount,
                                               this._mtBusinessVariablesSettings.Value.MaxCommission,
                                               this._mtBusinessVariablesSettings.Value.MinCommission,
                                               this._mtBusinessVariablesSettings.Value.IvaPorcent,
                                               this._mtBusinessVariablesSettings.Value.PorcentOnDemandPayment);
        }

        private async Task<decimal> RetrieveDeferredAmount(string placeName, string placeId, string ally)
        {
            Expression<Func<MTParkingPrice, bool>> ei = e => (e.PlaceName == placeName ||
                                                              e.PlaceId == placeId) &&
                                                              e.Enabled &&
                                                              e.Ally == ally;

            var result = await this._aplicationRepository.GetFirstOrDefaultAsync(ei);
            return result?.Price ?? 0m;
        }

        private void SendSmsParkingAsync(string parkingName, string localIdentifier)
        {
            if (string.IsNullOrEmpty(parkingName) || string.IsNullOrEmpty(localIdentifier))
                return;

            var sendSmsRequest = new SendSmsRequestDto
            {
                parkingName = parkingName,
                carPlate = localIdentifier
            };

            this._bgwSendNotificationPaymentBusiness.TaskBackGroundWorker(async scopedProvider =>
            {
                var sendSmsBusiness = scopedProvider.GetRequiredService<ISendSmsBusiness>();
                await sendSmsBusiness.SendSmsAsync(sendSmsRequest);

            });
        }

        private async Task<List<ModulePaymentMethodCard>> RetrieveModules()
        {
            Expression<Func<ModulePaymentMethodCard, bool>> ex = e => e.Enabled;
            return await this._aplicationRepository.GetToListAsync(ex);
        }

        private async Task<string> RetrievePlaceName(string placeId, string ally)
        {
            Expression<Func<MTParkingPrice, bool>> ei = e => e.PlaceId == placeId &&
                                                             e.Ally == ally &&
                                                             e.Enabled;

            var result = await this._aplicationRepository.GetFirstOrDefaultAsync(ei);
            return result?.PlaceName ?? string.Empty;
        }

        #endregion

    }
}


