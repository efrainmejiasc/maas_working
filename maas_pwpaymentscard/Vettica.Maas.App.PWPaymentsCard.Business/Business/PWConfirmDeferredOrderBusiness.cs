using Amazon.Runtime.Internal;
using AutoMapper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Linq.Expressions;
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
    public class PWConfirmDeferredOrderBusiness : IPWConfirmDeferredOrderBusiness
    {
        private readonly IMapper _mapper;
        private readonly PWAuthSettings _pwAuthSettings;
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWHttpRequestService _pwHttpRequestservice;
        private readonly IAplicationRepository _aplicationRepository;
        public PWConfirmDeferredOrderBusiness(IMapper mapper,
                                              IPWHttpRequestService pwHttpRequestservice,
                                              PWEndPointUrlSettings endPointUrlSettings,
                                              PWAuthSettings pwAuthSettings,
                                              IAplicationRepository aplicationRepository)
        {
            this._mapper = mapper;
            this._pwHttpRequestservice = pwHttpRequestservice;
            this._endPointUrlSettings = endPointUrlSettings;
            this._pwAuthSettings = pwAuthSettings;
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<PWConfirmDeferredOrderResponseDto> ConfirmDeferredOrderBusinessAsync(ConfirmDeferredOrderRequestDto model)
        {
            Expression<Func<PWExecuteOrderTcClient, bool>> um = e => e.CognitoUserId == model.cognitoUserId &&
                                                                e.OrderUuid.ToUpper() == model.order_uuid.ToUpper() &&
                                                                e.PwResponseTransactionId == model.reference;

            var objExecuteOrder = await _aplicationRepository.GetFirstOrDefaultAsync(um);

            if (objExecuteOrder == null)
                return new PWConfirmDeferredOrderResponseDto
                {
                    httpCode = 404,
                    statusRequest = false,
                    moreInformation = "No se ha encontrado la orden pendiente de confirmación"
                };

            await UpdatePWDeferredTransactionAsync(model, PaymentWorkflowStatus.START_CONFIRM.ToString(), false);

            var modelRequest = this._mapper.Map<PWConfirmDeferredOrderRequestDto>(model);

            var estados = new List<string> { "CREATED", "SUCCESS", "PENDING_PROCESSOR_RESPONSE" };
            var objConfirmDeferredOrder = await this._pwHttpRequestservice.PostHttpRequestApiTc<PWConfirmDeferredOrderRequestDto,
                                                                                               PWConfirmDeferredOrderResponseDto>
                                                                                              (this._endPointUrlSettings.ConfirmDeferredOrder,
                                                                                               modelRequest);
            if (objConfirmDeferredOrder.httpCode >= 200 && objConfirmDeferredOrder.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objConfirmDeferredOrder.objJson))
                {
                    objConfirmDeferredOrder.data = JsonConvert.DeserializeObject<PWConfirmDeferredOrderResponse>(objConfirmDeferredOrder.objJson);

                    if (estados.Contains(objConfirmDeferredOrder.data.item.order.status))
                    {
                        await UpdateExecuteOrderAsync(objConfirmDeferredOrder, objExecuteOrder);
                        await UpdatePWDeferredTransactionAsync(model, PaymentWorkflowStatus.CONFIRMED.ToString(), true);
                    }
                    else
                    {
                        await UpdateExecuteOrderAsync(objExecuteOrder, objConfirmDeferredOrder.httpCode, objConfirmDeferredOrder.httpMessage);
                        await UpdatePWDeferredTransactionAsync(model, PaymentWorkflowStatus.ERROR_CONFIRMED.ToString() + "_" + objConfirmDeferredOrder.httpCode.ToString(), false);
                    }

                }
                else
                    objConfirmDeferredOrder.moreInformation = "Payments Way respondio OK, pero sin datos";
            }
            else
            {
                if (!string.IsNullOrEmpty(objConfirmDeferredOrder.objJson))
                {
                    await UpdateExecuteOrderAsync(objExecuteOrder, objConfirmDeferredOrder.httpCode, objConfirmDeferredOrder.httpMessage);
                    await UpdatePWDeferredTransactionAsync(model, PaymentWorkflowStatus.ERROR_CONFIRMED.ToString() + "_" + objConfirmDeferredOrder.httpCode.ToString(), false);
                }
                else
                    objConfirmDeferredOrder.moreInformation = "Payments Way respondio," + objConfirmDeferredOrder.httpCode.ToString() + " pero sin datos";

            }

            return objConfirmDeferredOrder;
        }


        #region METODOS_PRIVADOS

        private async Task<PWExecuteOrderTcClient> UpdateExecuteOrderAsync(PWConfirmDeferredOrderResponseDto model, PWExecuteOrderTcClient entity)
        {
            entity.PwResponseStatus = PaymentWorkflowStatus.SUCCESS.ToString();
            entity.ConfirmDeferred = true;
            entity.PwResponseErrorCode = model.data.item.code != 200 ? model.data.item.code.ToString() : string.Empty;
            entity.PwResponseErrorDescription = model.data.item.code != 200 ? model.data.item.message ?? "Error en la confirmación" : string.Empty;

            return await this._aplicationRepository.UpdateEntityNotTrackingAsync(entity);
        }

        private async Task<PWExecuteOrderTcClient> UpdateExecuteOrderAsync(PWExecuteOrderTcClient entity, int httpCode, string httpMessage)
        {
            entity.ConfirmDeferred = httpCode == 200;
            entity.PwResponseErrorCode = httpCode.ToString();
            entity.PwResponseErrorDescription = !string.IsNullOrEmpty(httpMessage) ? httpMessage : "sin informacion";

            return await this._aplicationRepository.UpdateEntityNotTrackingAsync(entity);
        }

        private async Task<PWDeferredTransaction> UpdatePWDeferredTransactionAsync(ConfirmDeferredOrderRequestDto model, string status, bool confirm)
        {
            Expression<Func<PWDeferredTransaction, bool>> um = e => e.PwResponseTransactionId == model.reference;
            var pwDeferredTransaction = await _aplicationRepository.GetFirstOrDefaultAsync(um);

            if (pwDeferredTransaction == null)
                throw new InvalidOperationException("PWDeferredTransaction no encontrada");

            pwDeferredTransaction.PwResponseTransactionId = model.reference;
            pwDeferredTransaction.Status = status;
            pwDeferredTransaction.Confirm = confirm;

            if (status == PaymentWorkflowStatus.CONFIRMED.ToString())
            {
                var pwTransaction = await RetrievePWTransaction(model.reference, model.cognitoUserId);

                if (pwTransaction == null)
                    throw new InvalidOperationException("PWTransaction no encontrada");

                if (pwTransaction.Amount == pwDeferredTransaction.DeferredAmountFinal)
                {
                    pwDeferredTransaction.DeferredAmountDifference = 0;
                    pwDeferredTransaction.DeferredAmountDebit = pwTransaction.Amount;
                }
                else if (pwTransaction.Amount > pwDeferredTransaction.DeferredAmountFinal)
                {
                    pwDeferredTransaction.DeferredAmountDifference = pwTransaction.Amount - pwDeferredTransaction.DeferredAmountFinal;
                    pwDeferredTransaction.DeferredAmountDebit = pwTransaction.Amount;
                }
                else if (pwTransaction.Amount < pwDeferredTransaction.DeferredAmountFinal)
                {
                    pwDeferredTransaction.DeferredAmountDifference = pwDeferredTransaction.DeferredAmountFinal - pwTransaction.Amount;
                    pwDeferredTransaction.DeferredAmountDebit = pwTransaction.Amount;
                }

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

        #endregion 
    }
}
