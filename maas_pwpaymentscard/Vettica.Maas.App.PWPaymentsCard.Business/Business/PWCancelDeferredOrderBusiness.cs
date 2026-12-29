using Amazon.Runtime.Internal;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Linq.Expressions;
using System.Net.NetworkInformation;
using System.Threading.Channels;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWCancelDeferredOrderBusiness : IPWCancelDeferredOrderBusiness
    {
        private readonly IMapper _mapper;
        private readonly PWAuthSettings _pwAuthSettings;
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWHttpRequestService _pwHttpRequestservice;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly BackGroundWorkerBusiness _backGroundWorkerBusiness;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;
        public PWCancelDeferredOrderBusiness(IMapper mapper,
                                             IPWHttpRequestService pwHttpRequestservice,
                                             PWEndPointUrlSettings endPointUrlSettings,
                                             PWAuthSettings pwAuthSettings,
                                             IAplicationRepository aplicationRepository,
                                             BackGroundWorkerBusiness backGroundWorkerBusiness,
                                             IAppCryptographySecurityBussiness appCryptographySecurityBussiness)
        {
            this._mapper = mapper;
            this._pwHttpRequestservice = pwHttpRequestservice;
            this._endPointUrlSettings = endPointUrlSettings;
            this._pwAuthSettings = pwAuthSettings;
            this._aplicationRepository = aplicationRepository;
            this._backGroundWorkerBusiness = backGroundWorkerBusiness;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
        }

        public async Task<PWCancelDeferredOrderResponseDto> CancelDeferredOrderBusinessAsync(CancelDeferredOrderRequestDto model)
        {
            Expression<Func<PWExecuteOrderTcClient, bool>> um = e => e.CognitoUserId == model.cognitoUserId &&
                                                                e.OrderUuid.ToUpper() == model.order_uuid.ToUpper() &&
                                                                e.PwResponseTransactionId == model.reference;

            var objExecuteOrder = await _aplicationRepository.GetFirstOrDefaultAsync(um);

            if (objExecuteOrder == null)
                return new PWCancelDeferredOrderResponseDto
                {
                    httpCode = 404,
                    statusRequest = false,
                    moreInformation = "No se ha encontrado la orden pendiente de confirmación"
                };

            await UpdatePWDeferredTransactionAsync(model, PaymentWorkflowStatus.START_CANCEL.ToString(), false);

            var modelRequest = this._mapper.Map<PWCancelDeferredOrderRequestDto>(model);


            var objCancelDeferredOrder = await this._pwHttpRequestservice.PostHttpRequestApiTc<PWCancelDeferredOrderRequestDto,
                                                                                               PWCancelDeferredOrderResponseDto>
                                                                                              (this._endPointUrlSettings.CancelDeferredOrder,
                                                                                               modelRequest);

            if (objCancelDeferredOrder.httpCode >= 200 && objCancelDeferredOrder.httpCode <= 299)
            {

                if (!string.IsNullOrEmpty(objCancelDeferredOrder.objJson))
                {
                    objCancelDeferredOrder.data = JsonConvert.DeserializeObject<PWCancelDeferredOrderResponse>(objCancelDeferredOrder.objJson);
                    {
                        await UpdateExecuteOrderAsync(objCancelDeferredOrder, objExecuteOrder);
                        await UpdatePWDeferredTransactionAsync(model, PaymentWorkflowStatus.CANCELED.ToString(), true);
                    }
                }
                else
                    objCancelDeferredOrder.moreInformation = "Payments Way respondio OK, pero sin datos";
            }
            else
            {
                if (!string.IsNullOrEmpty(objCancelDeferredOrder.objJson))
                {
                    await UpdateExecuteOrderAsync(objExecuteOrder, objCancelDeferredOrder.httpCode, objCancelDeferredOrder.httpMessage);
                    await UpdatePWDeferredTransactionAsync(model, PaymentWorkflowStatus.ERROR_CANCELED.ToString() + "_" + objCancelDeferredOrder.httpCode.ToString(), false);
                }
                else
                    objCancelDeferredOrder.moreInformation = "Payments Way respondio," + objCancelDeferredOrder.httpCode.ToString() + " pero sin datos";

            }

            return objCancelDeferredOrder;
        }

        #region METODOS_PRIVADOS
        private async Task<PWExecuteOrderTcClient> UpdateExecuteOrderAsync(PWCancelDeferredOrderResponseDto model, PWExecuteOrderTcClient entity)
        {
            entity.PwResponseStatus = PaymentWorkflowStatus.CANCELED.ToString();
            entity.CancelDeferred = true;
            entity.PwResponseErrorCode = model.data.item.code != 200 ? model.data.item.code.ToString() : string.Empty;
            entity.PwResponseErrorDescription = model.data.item.code != 200 ? model.data.item.message ?? "Error en la cancelación" : string.Empty;

            return await this._aplicationRepository.UpdateEntityNotTrackingAsync(entity);
        }

        private async Task<PWExecuteOrderTcClient> UpdateExecuteOrderAsync(PWExecuteOrderTcClient entity, int httpCode, string httpMessage)
        {
            entity.CancelDeferred = httpCode == 200;
            entity.PwResponseErrorCode = httpCode.ToString();
            entity.PwResponseErrorDescription = httpMessage;

            return await this._aplicationRepository.UpdateEntityNotTrackingAsync(entity);
        }


        private async Task<PWDeferredTransaction> UpdatePWDeferredTransactionAsync(CancelDeferredOrderRequestDto model, string status, bool cancel)
        {
            Expression<Func<PWDeferredTransaction, bool>> um = e => e.PwResponseTransactionId == model.reference;
            var pwDeferredTransaction = await _aplicationRepository.GetFirstOrDefaultAsync(um);

            if (pwDeferredTransaction == null)
                throw new InvalidOperationException("PWDeferredTransaction no encontrada");

            pwDeferredTransaction.PwResponseTransactionId = model.reference;
            pwDeferredTransaction.Status = status;
            pwDeferredTransaction.Cancel = cancel;
            pwDeferredTransaction.DeferredAmountDifference = 0;
            pwDeferredTransaction.DirectCancel = model.directCancel;


            if (status == PaymentWorkflowStatus.CANCELED.ToString())
            {
                var pwTransaction = await RetrievePWTransaction(model.reference, model.cognitoUserId);
                if (pwTransaction == null)
                    throw new InvalidOperationException("PWTransaction no encontrada");

                if (pwTransaction.Amount > pwDeferredTransaction.DeferredAmountFinal)
                    pwDeferredTransaction.DeferredAmountDifference = pwTransaction.Amount - pwDeferredTransaction.DeferredAmountFinal;
                else if (pwTransaction.Amount < pwDeferredTransaction.DeferredAmountFinal)
                    pwDeferredTransaction.DeferredAmountDifference = pwDeferredTransaction.DeferredAmountFinal - pwTransaction.Amount;

                pwDeferredTransaction.StatusOK = true;
                pwDeferredTransaction.ConfirmationDate = DateTime.Now;
            }

            return await this._aplicationRepository.UpdateEntityNotTrackingAsync(pwDeferredTransaction);
        }


        private async Task<PWTransaction> RetrievePWTransaction(string reference, string cognitoUserId)
        {
            Expression<Func<PWTransaction, bool>> tr = e => (e.PwResponseTransactionId == reference || e.ParentPwTransactionId == reference) &&
                                                             e.CognitoUserId == cognitoUserId;
            return await _aplicationRepository.GetFirstOrDefaultAsync(tr);
        }

        private void ReverseTransaction(string cognitoUserId,
                                        string idTransaction,
                                        CancelDeferredOrderRequestDto cancelModel)
        {
            var reverseTransactionRequest = new ReverseTransactionRequestDto()
            {
                cognitoUserId = cognitoUserId,
                idTransaction = idTransaction
            };

            this._backGroundWorkerBusiness.TaskBackGroundWorker(async scopedProvider =>
            {
                var pwReverseTransaction = scopedProvider.GetRequiredService<IPWReverseTransactionBusiness>();
                var response = await pwReverseTransaction.ReverseTransactionBusinessAsync(reverseTransactionRequest);
                if (response.httpCode == 200)
                {
                    var deferredService = scopedProvider.GetRequiredService<IPWUpdatePWDeferredTransactionBusiness>();
                    await deferredService.UpdateCancelPWDeferredTransactionAsync(cancelModel, PaymentWorkflowStatus.CANCELED.ToString(), true);
                }
            });

        }

        #endregion
    }
}
