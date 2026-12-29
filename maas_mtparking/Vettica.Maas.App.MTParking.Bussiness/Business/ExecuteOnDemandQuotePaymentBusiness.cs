using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Xml.Schema;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Bussiness.MapperProfile;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Request;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;
using static System.Collections.Specialized.BitVector32;
using static Vettica.Maas.App.MTParking.Common.Application.EnumCommon;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class ExecuteOnDemandQuotePaymentBusiness : IExecuteOnDemandQuotePaymentBusiness
    {
        private readonly IMapperExplicit _mapperExplicit;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly PWEndPointUrlSettings _pwEndPointUrlSettings;
        private readonly IRetrieveNameAllyApiKey _retrieveNameAllyApiKey;
        private readonly IMaasHttpRequestService _maasHttpRequestService;
        private readonly IUpdateCustomerBusiness _updateCustomerBusiness;
        IOptions<MTBusinessVariablesSettings> _mtBusinessVariablesSettings;
        private readonly IParkingSessionCustomerRepository _parkingSessionCustomerRepository;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;
        private readonly BackGroundWorkerBusiness _bgwSendNotificationPaymentBusiness;

        public ExecuteOnDemandQuotePaymentBusiness(IAplicationRepository aplicationRepository,
                                                   IMapperExplicit mapperExplicit,
                                                   PWEndPointUrlSettings pwEndPointUrlSettings,
                                                   IHttpContextAccessor httpContextAccessor,
                                                   IMaasHttpRequestService maasHttpRequestService,
                                                   IUpdateCustomerBusiness updateCustomerBusiness,
                                                   IRetrieveNameAllyApiKey retrieveNameAllyApiKey,
                                                   IOptions<MTBusinessVariablesSettings> mtBusinessVariablesSettings,
                                                   IAppCryptographySecurityBussiness appCryptographySecurityBussiness,
                                                   IParkingSessionCustomerRepository parkingSessionCustomerRepository,
                                                   BackGroundWorkerBusiness bgwSendNotificationPaymentBusiness)
        {
            this._mapperExplicit = mapperExplicit;
            this._aplicationRepository = aplicationRepository;
            this._pwEndPointUrlSettings = pwEndPointUrlSettings;
            this._maasHttpRequestService = maasHttpRequestService;
            this._updateCustomerBusiness = updateCustomerBusiness;
            this._retrieveNameAllyApiKey = retrieveNameAllyApiKey;
            this._httpContextAccessor = httpContextAccessor;
            this._mtBusinessVariablesSettings = mtBusinessVariablesSettings;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
            this._parkingSessionCustomerRepository = parkingSessionCustomerRepository;
            this._bgwSendNotificationPaymentBusiness = bgwSendNotificationPaymentBusiness;
        }


        public async Task<PWExecuteOnDemandQuotePaymentCustomerResponseAppDto> ExecuteOnDemandQuotePaymentAsync(PWExecuteOnDemandQuotePaymentCustomerRequestAppDto model)
        {
        
            PWExecuteOnDemandQuotePaymentCustomerResponseAppDto result = new();
            PWExecuteOnDemandQuotePaymentCustomerResponse single = new();
            result.data = new List<PWExecuteOnDemandQuotePaymentCustomerResponse>();

            var sessionPendings = await this._parkingSessionCustomerRepository.RetrieveSessionPendingByListSessionId(model.pendingSessions);

            foreach (var session in sessionPendings)
            {
                var paymentsSession = await RetrievePaymentsSession(session.SessionId);
                var amountPaid = paymentsSession.Where(x => x.SessionId == session.SessionId).Sum(x => x.AmountDeferred);
                var amountPending = (Convert.ToDecimal(session.AmountDue) - Convert.ToDecimal(session.AmountPaid)) - amountPaid;

                var totalAmount =  amountPending;
                var surchargeAmount = CommissionAmount(totalAmount);
                var pwExecuteOnDemandQuotePaymentRequest = SetPWExecuteOnDemandQuotePaymentRequest(model.cognitoUserId, totalAmount.ToString(), string.Empty,session.MaasAppId);
                var json_content = JsonConvert.SerializeObject(pwExecuteOnDemandQuotePaymentRequest);

                var pwExecuteOnDemandQuotePaymentResponse = await this._maasHttpRequestService.Post
                                                                 <PWExecuteOnDemandQuotePaymentResponseAppDto>
                                                                 (this._pwEndPointUrlSettings.UrlBase +
                                                                  this._pwEndPointUrlSettings.CardParkingOnDemandQuotePayment,
                                                                  json_content);

                var httpCode = pwExecuteOnDemandQuotePaymentResponse.httpCode;
                if (httpCode >= 200 && httpCode <= 299)
                {
                    single.PaymentStatus = SessionWorkFlow.PAID_REQUEST_CLIENT.ToString();
                    single.PaymentDate = DateTime.Now;
                    single.SurchargeAmount = surchargeAmount;

                    await UpdateEndedSession(session, single, pwExecuteOnDemandQuotePaymentResponse.maasAppId, session.Ally);
                    await UpdateCreateSession(session.SessionId, pwExecuteOnDemandQuotePaymentResponse.maasAppId, session.Ally);
                    var updateMTParkingDeferredPayment = await UpdateMTParkingDeferredPayment(session.MaasAppId, model.cognitoUserId, session.Ally);
                    await InsertMTParkingDeferredPayment(pwExecuteOnDemandQuotePaymentResponse.maasAppId, model.cognitoUserId, session.Ally, totalAmount, session.SessionId);

                    var customer = await MTParkingCustomer(session.LocalIdentifier, session.CredentialType);
                    SendNotificationPaymentAlly(session.Ally,
                                                customer, 
                                                totalAmount, 
                                                surchargeAmount, 
                                                pwExecuteOnDemandQuotePaymentResponse.maasAppId, 
                                                updateMTParkingDeferredPayment.TransactionId,
                                                session.PlaceId,
                                                session.QuoteId,
                                                session.SessionId);
                }
                else
                {
                    single.PaymentStatus = session.PaymentStatus;
                    single.PaymentDate = Convert.ToDateTime(session.PaymentDate);
                }

                var maasappid = httpCode == 200 ? pwExecuteOnDemandQuotePaymentResponse.maasAppId : session.MaasAppId;
                single = SetSingleSession(single,session, maasappid, totalAmount);
                single = await SetSingleDataCard(single, maasappid);
                result.data.Add(single);
                single = new();
            }

            result.httpCode = 200;
            result.statusRequest = true;

            return result;
        }


        #region METODOS_PRIVADOS

        private async Task<PWExecuteOnDemandQuotePaymentCustomerResponse> SetSingleDataCard(PWExecuteOnDemandQuotePaymentCustomerResponse single,
                                                                                    string maasAppId)
        {
            var dataCardCustomer = await this._parkingSessionCustomerRepository.RetrieveDataCardCustomer(maasAppId);
            if (dataCardCustomer != null)
            {
                single.CardBrand = dataCardCustomer.CardBrand;
                single.CardLastFourNumber = this._appCryptographySecurityBussiness.Decrypted(dataCardCustomer.CardLastFourNumber);
            }
            return single;
        }
        private async Task<MTParkingCreateSession> UpdateCreateSession(string sessionId,
                                                                       string maasAppId,
                                                                       string ally)
        {
            Expression<Func<MTParkingCreateSession, bool>> ex = e => e.SessionId == sessionId && e.Ally == ally;
            var createSession = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            createSession.MaasAppId = maasAppId;

            await this._aplicationRepository.UpdateAsync(createSession);

            return createSession;
        }


        private async Task<MTParkingEndedSession> UpdateEndedSession(RetrieveParkingCustomerServiceEndedLastResponse session,
                                                                      PWExecuteOnDemandQuotePaymentCustomerResponse single,
                                                                      string maasAppId,
                                                                      string ally)
        {
            Expression<Func<MTParkingEndedSession, bool>> ex = e => e.SessionId == session.SessionId && e.Ally == ally;
            var endedSession = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            endedSession.MaasAppId = maasAppId;
            endedSession.PaymentStatus = single.PaymentStatus = SessionWorkFlow.PAID_REQUEST_CLIENT.ToString();
            endedSession.PaymentDate = single.PaymentDate = Utilities.TimeColombia();

            await this._aplicationRepository.UpdateAsync(endedSession);

            return endedSession;
        }

        private static PWExecuteOnDemandQuotePaymentCustomerResponse SetSingleSession(PWExecuteOnDemandQuotePaymentCustomerResponse single,
                                                                                       RetrieveParkingCustomerServiceEndedLastResponse session,
                                                                                       string maasAppId,
                                                                                       decimal totalAmount)
        {
            single.SessionId = session.SessionId;
            single.PlaceId = session.PlaceId;
            single.CredentialType = session.CredentialType;
            single.LocalIdentifier = session.LocalIdentifier;
            single.ActualStart = session.ActualStart;
            single.ActualEnd = session.ActualEnd;
            single.MaasAppId = maasAppId;
            single.AmountDue = session.AmountDue;
            single.AmountPaid = session.AmountPaid;
            single.BasicAmount = totalAmount - single.SurchargeAmount;
            single.TotalAmount = totalAmount;
            single.SurchargeAmount = session.SurchargeAmount;
            single.EnlapsedTime = Utilities.GetElapsedHoursAndMinutes(Convert.ToDateTime(session.ActualStart), Convert.ToDateTime(session.ActualEnd));
            var minutesElapsed = Utilities.CalculateMinutesElapsed(Convert.ToDateTime(single.ActualStart), Convert.ToDateTime(single.ActualEnd));
            single.AmountMinute = minutesElapsed == 0 ? 0 : single.TotalAmount / minutesElapsed;

            return single;
        }

        private PWExecuteOnDemandQuotePaymentRequestAppDto SetPWExecuteOnDemandQuotePaymentRequest(string cocnitoUserId,
                                                                                                   string amount,
                                                                                                   string externalOrder,
                                                                                                   string maasAppIdDeferred)
        {
            return new PWExecuteOnDemandQuotePaymentRequestAppDto()
            {
                cognitoUserId = cocnitoUserId,
                amount = amount,
                external_order = externalOrder,
                maasAppIdDeferred = maasAppIdDeferred
            };
        }


        private async Task<MTParkingDeferredPayment> UpdateMTParkingDeferredPayment(string maasAppIdOriginal,string cognitoUserId,string ally)
        {
            Expression<Func<MTParkingDeferredPayment, bool>> ez = e => e.MaasAppId == maasAppIdOriginal && 
                                                                       e.CognitoUserId == cognitoUserId && 
                                                                       e.Ally == ally;
            var deferredPayment = await this._aplicationRepository.GetFirstOrDefaultAsync(ez);
            if (deferredPayment != null)
            {
                deferredPayment.PaymentStatus = SessionWorkFlow.CANCELED.ToString();
                await this._aplicationRepository.UpdateAsync(deferredPayment);
            }

            return deferredPayment;
        }

        private async Task<MTParkingDeferredPayment> InsertMTParkingDeferredPayment(string maasAppIdNew, 
                                                                                    string cognitoUserId,
                                                                                    string ally,
                                                                                    decimal amount, 
                                                                                    string sessionId)
        {
            Expression<Func<PWTransaction, bool>> ex = e => e.CognitoUserId == cognitoUserId && e.MaasAppId == maasAppIdNew;
            var pwTransaction= await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            Expression<Func<PWExecuteOrderTcClient, bool>> ez = e => e.CognitoUserId == cognitoUserId && e.PwResponseTransactionId == pwTransaction.PwResponseTransactionId;
            var pwExecuteOrder = await this._aplicationRepository.GetFirstOrDefaultAsync(ez);

            var deferredPayment = new MTParkingDeferredPayment();
            deferredPayment.MTParkingDeferredPaymentId = 0;
            deferredPayment.SessionId = sessionId;
            deferredPayment.Amount = amount;
            deferredPayment.AmountDeferred = amount;
            deferredPayment.MaasAppId = maasAppIdNew;
            deferredPayment.PaymentStatus = SessionWorkFlow.CONFIRMED.ToString();
            deferredPayment.OrderUuid = pwExecuteOrder.OrderUuid;
            deferredPayment.TransactionId = pwTransaction.PwResponseTransactionId;
            deferredPayment.CreateDate = DateTime.UtcNow;
            deferredPayment.CognitoUserId = cognitoUserId;
            deferredPayment.PwCustomerCardId = pwExecuteOrder.PwCustomerCardId;
            deferredPayment.Ally = ally;

            return await this._aplicationRepository.InsertAsync(deferredPayment);
        }

        private async Task<MTParkingCustomer> MTParkingCustomer(string localIdentifier, string credentialType)
        {
            Expression<Func<MTParkingCustomer, bool>> ez = e => e.LocalIdentifier == localIdentifier && e.Type == credentialType;
            return await this._aplicationRepository.GetFirstOrDefaultAsync(ez);
        }

        private void SendNotificationPaymentAlly(string ally,
                                                 MTParkingCustomer customer,
                                                 decimal amountDeferred,
                                                 decimal amountSurcharge,
                                                 string maasAppId,
                                                 string transactionId,
                                                 string placeId,
                                                 string quoteId,
                                                 string sessionId)
        {

            var requestModel = this._mapperExplicit.SetSendNotificationPaymentRequest(customer.CognitoUserId,
                                                                                      placeId,
                                                                                      quoteId,
                                                                                      DateTime.UtcNow,
                                                                                      maasAppId,
                                                                                      customer.LocalIdentifier,
                                                                                      customer.Type,
                                                                                      true,
                                                                                      Convert.ToDouble(amountDeferred),
                                                                                      Convert.ToDouble(amountSurcharge),
                                                                                      sessionId,
                                                                                      customer.CustomerId,
                                                                                      customer.ExternalId,
                                                                                      customer.Name,
                                                                                      customer.SurName,
                                                                                      customer.IdentificationType,
                                                                                      customer.IdentificationNumber,
                                                                                      customer.Email,
                                                                                      transactionId);

            this._bgwSendNotificationPaymentBusiness.TaskBackGroundWorker(async scopedProvider =>
            {
                var sendNotificationPaymentBusiness = scopedProvider.GetRequiredService<ISendNotificationPaymentBusiness>();
                await sendNotificationPaymentBusiness.SendNotificationPaymentBusinessAsync(ally, maasAppId, requestModel);

                var accountingService = scopedProvider.GetRequiredService<IAccountingPaymentInvoiceBusiness>();
                await accountingService.AccountingPaymentInvoiceRequestDtoAsync(customer.CognitoUserId, sessionId, transactionId);
            });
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

        private async Task<List<MTParkingDeferredPayment>> RetrievePaymentsSession(string sessionId)
        {
            Expression<Func<MTParkingDeferredPayment, bool>> ex = e => e.SessionId == sessionId;
            var paymentRecords = await this._aplicationRepository.GetToListAsync(ex);
            return paymentRecords;
        }

        #endregion
    }
}
