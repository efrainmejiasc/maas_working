using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Caching.Memory;
using System.Threading;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.Models;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Data.Repositories;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.Services;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWDeferredWorkFlowPaymentBusiness : IPWDeferredWorkFlowPaymentBusiness
    {
        private readonly IMapper _mapper;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly BackGroundWorkerBusiness _backGroundWorkerBusiness;
        private readonly IPWDeferredWorkFlowBusiness _pwDeferredWorkFlowBusiness;
        private readonly IPWWorkFlowDirectBusiness _pwWorkFlowDirectBusiness;
        private readonly IPWCancelDeferredOrderBusiness _pwCancelDeferredOrderBusiness;
        private readonly IPWConfirmDeferredOrderBusiness _pwConfirmDeferredOrderBusiness;
        private readonly ITaskRecoveryPaymentRepository _taskPaymentPendingRepository;
        private readonly EnvironmentVariables _environmentVariables;
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, SemaphoreSlim> _locks = new();

        public PWDeferredWorkFlowPaymentBusiness(IMapper mapper,
                                                 IAplicationRepository aplicationRepository,
                                                 BackGroundWorkerBusiness backGroundWorkerBusiness,
                                                 IPWDeferredWorkFlowBusiness pwDeferredWorkFlowBusiness,
                                                 ITaskRecoveryPaymentRepository taskPaymentPendingRepository,
                                                 IPWCancelDeferredOrderBusiness pwCancelDeferredOrderBusiness,
                                                 IPWConfirmDeferredOrderBusiness pwConfirmDeferredOrderBusiness,
                                                 IPWWorkFlowDirectBusiness _pwWorkFlowDirectBusiness,
                                                 EnvironmentVariables environmentVariables)
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
            this._backGroundWorkerBusiness = backGroundWorkerBusiness;
            this._pwDeferredWorkFlowBusiness = pwDeferredWorkFlowBusiness;
            this._taskPaymentPendingRepository = taskPaymentPendingRepository;
            this._pwCancelDeferredOrderBusiness = pwCancelDeferredOrderBusiness;
            this._pwConfirmDeferredOrderBusiness = pwConfirmDeferredOrderBusiness;
            this._pwWorkFlowDirectBusiness = _pwWorkFlowDirectBusiness;
            this._environmentVariables = environmentVariables;
        }
        public async Task<DeferredWorkFlowPaymentResponseDto> PWDeferredWorkFlowPaymentBussinessAsync(DeferredWorkFlowPaymentRequestDto model)
        {
            string lockKey = $"deferred_payment_lock_{model.reference}";
            var semaphore = _locks.GetOrAdd(lockKey, _ => new SemaphoreSlim(1, 1));

            bool isLocked = await semaphore.WaitAsync(TimeSpan.Zero);
            if (!isLocked) return SetResponse(409, false, "Transacción rechazada: El pago ya se encuentra en proceso.");

            try
            {
                var guidCognitoUserId = Guid.Parse(model.cognitoUserId);
                Expression<Func<UserMaasApp, bool>> um = e => e.CognitoUserId == guidCognitoUserId;
                var userMaasAppClient = await this._aplicationRepository.GetLastFirstOrDefaultAsync(um);
                if (userMaasAppClient == null)
                    return SetResponse(404, false, "No existe registro UserMaasApp");

                model.amount = decimal.TryParse(model.amountDebit, out var amount) ? Math.Ceiling(amount) : 0;
                var executeOrder = await this._taskPaymentPendingRepository.RetrieveDeferredPaymentPendingAsync(model.cognitoUserId, model.order_uuid);
                if (executeOrder == null)
                    return SetResponse(404, false, "Orden no encontrada");
                else if (model.amount <= 0 && model.confirm)
                    return SetResponse(422, false, "No se puede confirmar AMOUNT = " + model.amount);

                var additionalData = !string.IsNullOrEmpty(executeOrder.ModuleName) ? executeOrder.ModuleName : "No Suministrado";
                var pwDeferredTransaction = await UpdatePWDeferredTransactionAsync(model.reference, model.amount);
                if (pwDeferredTransaction == null)
                    return SetResponse(409, false, "El pago diferido ya se encuentra en proceso o ha sido finalizado previamente.");

                var status = string.Empty;
                if (!model.confirm)
                {
                    var cancelTransaction = await CancelDeferredOrderAsync(SetCancelOrderRequest(model, true));
                    status = cancelTransaction.httpCode >= 400 ? PaymentWorkflowStatus.PENDING_CONFIRMATION.ToString()
                                                               : PaymentWorkflowStatus.CANCELED.ToString();
                    cancelTransaction.data = await SetInfoTransactionResponse(executeOrder, status, cancelTransaction.httpCode, model.order_uuid);
                    return cancelTransaction;
                }
                else if (model.amount == executeOrder.Amount)
                {
                    var confirmTransaction = await ConfirmDeferredOrderAsync(SetConfirmOrderRequest(model));
                    status = confirmTransaction.httpCode >= 400 ? PaymentWorkflowStatus.PENDING_CONFIRMATION.ToString()
                                                                : PaymentWorkflowStatus.SUCCESS.ToString();
                    confirmTransaction.data = await SetInfoTransactionResponse(executeOrder, status, confirmTransaction.httpCode, model.order_uuid);
                    if (confirmTransaction.httpCode >= 400)
                        UpdateUserStatus(userMaasAppClient.PkUserId, pwDeferredTransaction.ModuleName, true, "Ejecucion pago fallida");
                    else if (confirmTransaction.httpCode == 200)
                    {
                        var paymentPending = await GetPendingPayment(model.cognitoUserId);
                        if (!paymentPending)
                            UpdateUserStatus(userMaasAppClient.PkUserId, pwDeferredTransaction.ModuleName, false, "No Pago pendiente");
                    }

                    return confirmTransaction;
                }
                else if (model.amount > executeOrder.Amount)        //model.amount = MontoFinal > executeOrder = MontoInicial
                {
                    //Confirmar moto original  (MontoInicial) por  executeOrder.Amount
                    var confirmTransaction = await ConfirmDeferredOrderAsync(SetConfirmOrderRequest(model));
                    status = confirmTransaction.httpCode >= 400 ? PaymentWorkflowStatus.PENDING_CONFIRMATION.ToString()
                                                                : PaymentWorkflowStatus.SUCCESS.ToString();
                    confirmTransaction.data = await SetInfoTransactionResponse(executeOrder, status, confirmTransaction.httpCode, model.order_uuid);
                    if (confirmTransaction.httpCode >= 400)
                    {
                        UpdateUserStatus(userMaasAppClient.PkUserId, pwDeferredTransaction.ModuleName, true, "Ejecucion pago fallida");
                        return confirmTransaction;
                    }
                    //Confirmar un sobre pago por la diferencia model.amount - executeOrder.Amount
                    var _amount = model.amount - executeOrder.Amount;
                    //////////////////////////////////
                    var completedPayment = await ProcessNewAmountAsync(model, executeOrder, _amount, additionalData, executeOrder.ModuleName, model.reference, executeOrder.MaasAppId);
                    ///////////////////////////////
                    if (completedPayment.httpCode >= 400)
                    {
                        UpdateUserStatus(userMaasAppClient.PkUserId, pwDeferredTransaction.ModuleName, true, "Ejecucion pago fallida");
                        return await SetInfoTransactionResponse(completedPayment, confirmTransaction, executeOrder.Amount, executeOrder.Amount, executeOrder.MaasAppId);
                    }

                    var paymentPending = await GetPendingPayment(model.cognitoUserId);
                    if (!paymentPending)
                        UpdateUserStatus(userMaasAppClient.PkUserId, pwDeferredTransaction.ModuleName, false, "No Pago pendiente");
                    // Completar informacion del pago
                    return await SetInfoTransactionResponse(confirmTransaction, completedPayment, model.amount, executeOrder.MaasAppId);
                }
                else if (model.amount < executeOrder.Amount)      //model.amount = MontoFinal < executeOrder = MontoInicial
                {
                    //Cancelar pago original por executeOrder.Amount
                    var cancelTransaction = await CancelDeferredOrderAsync(SetCancelOrderRequest(model, false));
                    status = cancelTransaction.httpCode >= 400 ? PaymentWorkflowStatus.PENDING_CONFIRMATION.ToString() :
                                                                 PaymentWorkflowStatus.CANCELED.ToString();
                    cancelTransaction.data = await SetInfoTransactionResponse(executeOrder, status, cancelTransaction.httpCode, model.order_uuid);
                    if (cancelTransaction.httpCode >= 400)
                        return cancelTransaction;

                    await Task.Delay(TimeSpan.FromSeconds(this._environmentVariables.DelayAfterCanceled));
                    ////////////////////////////////////////////////////////////////
                    //Confirmar un  pago inferior model.amount
                    var lessPayment = await ProcessNewAmountAsync(model, executeOrder, model.amount, additionalData, executeOrder.ModuleName, model.reference, executeOrder.MaasAppId);
                    ////////////////////////////////////////////////////////////////
                    if (lessPayment.httpCode >= 400)
                    {
                        UpdateUserStatus(userMaasAppClient.PkUserId, pwDeferredTransaction.ModuleName, true, "Ejecucion pago fallida");
                        return await SetInfoTransactionResponse(lessPayment, cancelTransaction, executeOrder.Amount, 0, executeOrder.MaasAppId);
                    }

                    var paymentPending = await GetPendingPayment(model.cognitoUserId);
                    if (!paymentPending)
                        UpdateUserStatus(userMaasAppClient.PkUserId, pwDeferredTransaction.ModuleName, false, "No Pago pendiente");
                    // Completar informacion del pago
                    return await SetInfoTransactionResponse(cancelTransaction, lessPayment, model.amount, executeOrder.MaasAppId);
                }

                return SetResponse(400, false, "Solicitud invalida");
            }
            finally
            {
                if (isLocked)
                {
                    semaphore.Release();
                    if (semaphore.CurrentCount == 1)
                    {
                        _locks.TryRemove(lockKey, out _);
                    }
                }
            }
        }

        #region METODOS_PRIVADOS

        private async Task<DeferredWorkFlowPaymentResponseDto> ProcessNewAmountAsync(DeferredWorkFlowPaymentRequestDto model,
                                                                                     DeferredPaymentPendingModel executeOrder,
                                                                                     decimal nuevoMonto,
                                                                                     string additionalData,
                                                                                     string moduleName,
                                                                                     string originalTransactionId = "",
                                                                                     string maasAppParentId = "")
        {
            var ipStaticColombia = Utilities.RandomColombiaBogotaIPv4();
            var newOrderRequest = new DeferredWorkFlowRequestDto
            {
                cognitoUserId = model.cognitoUserId,
                pwCustomerCardId = executeOrder.PwCustomerCardId,
                ip = ipStaticColombia,
                amount = nuevoMonto.ToString(),
                additionalData = additionalData,
                moduleName = moduleName,
                maasAppParentId = maasAppParentId,
                parentPwTransactionId = originalTransactionId
            };

            var newOrder = await this._pwDeferredWorkFlowBusiness.PWDeferredWorkFlowBussinessAsync(newOrderRequest,
                                                                                                  PaymentWorkflowStatus.COMPLEMENTARY_DEFERRED.ToString());
            if (newOrder.httpCode >= 400)
                return SetResponse(newOrder.httpCode, false, newOrder.httpMessage);

            var updatedModel = new DeferredWorkFlowPaymentRequestDto
            {
                cognitoUserId = model.cognitoUserId,
                order_uuid = newOrder.data.order_uuid,
                reference = newOrder.data.transactionId,
                amount = nuevoMonto,
                confirm = true,
            };

            var confirmOrderResponse = await ConfirmDeferredOrderAsync(SetConfirmOrderRequest(updatedModel));
            if (confirmOrderResponse.httpCode >= 400)
                return SetResponse(confirmOrderResponse.httpCode, false, confirmOrderResponse.httpMessage);

            PWTransaction pWTransaction = null;
            if (!string.IsNullOrEmpty(originalTransactionId))
            {
                pWTransaction = await UpdatePwTransactionParentAsync(originalTransactionId, newOrder.data.transactionId);
                if (pWTransaction == null)
                    return SetResponse(404, false, "No se pudo actualizar la transacción padre");
            }

            var transactionStatus = confirmOrderResponse.httpCode >= 400 ? PaymentWorkflowStatus.PENDING_CONFIRMATION.ToString() : PaymentWorkflowStatus.SUCCESS.ToString();
            var transactions = SetInfoTransactionResponse(newOrder.data.transactionId, pWTransaction.MaasAppId, nuevoMonto, transactionStatus, newOrder.data.order_uuid);
            confirmOrderResponse.data = new DeferredWorkFlowPaymentResponse { transactions = transactions };

            return confirmOrderResponse;
        }

        private DeferredWorkFlowPaymentResponseDto SetResponse(int httpCode, bool status, string description = "") =>
            new() { httpCode = httpCode, statusRequest = status, moreInformation = description };

        private ConfirmDeferredOrderRequestDto SetConfirmOrderRequest(DeferredWorkFlowPaymentRequestDto model) =>
            this._mapper.Map<ConfirmDeferredOrderRequestDto>(model);

        private CancelDeferredOrderRequestDto SetCancelOrderRequest(DeferredWorkFlowPaymentRequestDto model, bool directCancel)
        {
            var cancelDeferred = this._mapper.Map<CancelDeferredOrderRequestDto>(model);
            cancelDeferred.directCancel = directCancel;
            return cancelDeferred;
        }

        private async Task<DeferredWorkFlowPaymentResponseDto> ConfirmDeferredOrderAsync(ConfirmDeferredOrderRequestDto model)
        {
            var response = await this._pwConfirmDeferredOrderBusiness.ConfirmDeferredOrderBusinessAsync(model);
            return response.httpCode >= 400
                ? SetResponse(response.httpCode, response.statusRequest, response.httpMessage)
                : SetResponse(200, true, PaymentWorkflowStatus.SUCCESS.ToString());
        }

        private async Task<DeferredWorkFlowPaymentResponseDto> CancelDeferredOrderAsync(CancelDeferredOrderRequestDto model)
        {
            var response = await this._pwCancelDeferredOrderBusiness.CancelDeferredOrderBusinessAsync(model);
            return response.httpCode >= 400
                ? SetResponse(response.httpCode, response.statusRequest, response.httpMessage)
                : SetResponse(200, true, PaymentWorkflowStatus.SUCCESS.ToString());
        }

        private async Task<PWTransaction> UpdatePwTransactionParentAsync(string originalTransactionId, string newTransactionId)
        {
            Expression<Func<PWTransaction, bool>> ex = e => e.PwResponseTransactionId == newTransactionId;
            var entity = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            if (entity == null)
                return null;

            entity.ParentPwTransactionId = originalTransactionId;
            return await this._aplicationRepository.UpdateEntityNotTrackingAsync(entity);
        }

        private async Task<DeferredWorkFlowPaymentResponse> SetInfoTransactionResponse(DeferredPaymentPendingModel executeOrder,
                                                                                       string status,
                                                                                       int httpCode,
                                                                                       string orderUuid = "")
        {
            var deferredTransactions = await RetrieveDeferredTransactionsAsync(executeOrder.MaasAppId);
            var mappedTransactions = _mapper.Map<List<PWDeferredTransactionResponse>>(deferredTransactions);

            decimal debitAmount = 0;
            if (status != PaymentWorkflowStatus.PENDING_CONFIRMATION.ToString() && status != PaymentWorkflowStatus.CANCELED.ToString())
                debitAmount = (httpCode == 200 ? executeOrder.Amount : 0);


            var response = new DeferredWorkFlowPaymentResponse
            {
                originalAmount = executeOrder.Amount,
                debitAmount = debitAmount,
                transactions = new List<TransactionDetail>
                  {
                    new TransactionDetail
                    {
                        transactionId = executeOrder.TransactionId,
                        maasAppId = executeOrder.MaasAppId,
                        amount = executeOrder.Amount,
                        transactionStatus = status,
                        transactionDate = DateTime.Now,
                        orderUuid = orderUuid
                    }
                  },
                deferredTransaction = new DeferredTransactionResponse
                {
                    deferredTransactions = mappedTransactions
                }
            };

            return response;
        }

        private async Task<DeferredWorkFlowPaymentResponseDto> SetInfoTransactionResponse(DeferredWorkFlowPaymentResponseDto status,
                                                                                          DeferredWorkFlowPaymentResponseDto info,
                                                                                          decimal originalAmount,
                                                                                          decimal debitAmount,
                                                                                          string maasAppId)
        {
            var deferredTransactions = await RetrieveDeferredTransactionsAsync(maasAppId);
            var mappedTransactions = _mapper.Map<List<PWDeferredTransactionResponse>>(deferredTransactions);

            var transactionsList = new List<TransactionDetail>();
            if (info.data?.transactions?.Count > 0)
            {
                transactionsList.Add(new TransactionDetail
                {
                    transactionId = info.data.transactions[0].transactionId,
                    maasAppId = info.data.transactions[0].maasAppId,
                    amount = info.data.transactions[0].amount,
                    transactionStatus = info.data.transactions[0].transactionStatus,
                    transactionDate = info.data.transactions[0].transactionDate,
                    orderUuid = info.data.transactions[0].orderUuid
                });
            }

            if (status.data?.transactions?.Count > 0)
            {
                transactionsList.Add(new TransactionDetail
                {
                    transactionId = status.data.transactions[0].transactionId,
                    maasAppId = status.data.transactions[0].maasAppId,
                    amount = status.data.transactions[0].amount,
                    transactionStatus = status.data.transactions[0].transactionStatus,
                    transactionDate = status.data.transactions[0].transactionDate,
                    orderUuid = info.data.transactions[0].orderUuid
                });
            }

            var response = new DeferredWorkFlowPaymentResponseDto
            {
                httpCode = status.httpCode,
                statusRequest = status.statusRequest,
                httpMessage = status.httpMessage,
                moreInformation = status.moreInformation,
                data = new DeferredWorkFlowPaymentResponse
                {
                    originalAmount = originalAmount,
                    debitAmount = debitAmount,
                    transactions = transactionsList,
                    deferredTransaction = new DeferredTransactionResponse
                    {
                        deferredTransactions = mappedTransactions
                    }
                }
            };

            return response;
        }

        private List<TransactionDetail> SetInfoTransactionResponse(string transactionId,
                                                                   string maasAppId,
                                                                   decimal amount,
                                                                   string status,
                                                                   string orderUuid)
        {
            return new List<TransactionDetail>
                       {
                         new TransactionDetail
                         {
                           transactionId = transactionId,
                           maasAppId = maasAppId,
                           amount = amount,
                           transactionStatus = status,
                           transactionDate = DateTime.Now,
                           orderUuid =  orderUuid
                         }
                      };
        }

        private async Task<DeferredWorkFlowPaymentResponseDto> SetInfoTransactionResponse(DeferredWorkFlowPaymentResponseDto first,
                                                                                          DeferredWorkFlowPaymentResponseDto second,
                                                                                          decimal debitAmount,
                                                                                          string maasAppId)
        {
            var deferredTransactions = await RetrieveDeferredTransactionsAsync(maasAppId);
            var mappedTransactions = _mapper.Map<List<PWDeferredTransactionResponse>>(deferredTransactions);

            second.data.transactions[0].transactionStatus = PaymentWorkflowStatus.SUCCESS.ToString();
            first.data.transactions.Add(second.data.transactions[0]);
            first.data.debitAmount = debitAmount;
            first.data.deferredTransaction = null;
            first.data.deferredTransaction = new DeferredTransactionResponse
            {
                deferredTransactions = mappedTransactions
            };

            return first;
        }


        private Task<List<PWDeferredTransaction>> RetrieveDeferredTransactionsAsync(string maasAppId)
        {
            Expression<Func<PWDeferredTransaction, bool>> x = e => e.MaasAppId == maasAppId ||
                                                                   e.MaasAppIdParent == maasAppId;

            var deferredTransactions = this._aplicationRepository.GetToListAsync(x);

            return deferredTransactions;
        }



        private async Task<PWDeferredTransaction> UpdatePWDeferredTransactionAsync(string transactionId, decimal amountFinal)
        {
            Expression<Func<PWDeferredTransaction, bool>> um = e => e.PwResponseTransactionId == transactionId;
            var pwDeferredTransaction = await _aplicationRepository.GetFirstOrDefaultAsync(um);

            if (pwDeferredTransaction == null)
                throw new InvalidOperationException("PWDeferredTransaction no encontrada");

            // Lista Negra extendida para evitar doble débito, concurrencia de pasos intermedios y estados incompletos.
            var estadosEvitar = new[]
            {
                // Estados de éxito o finalizados
                PaymentWorkflowStatus.SUCCESS.ToString(),
                PaymentWorkflowStatus.CONFIRMED.ToString(),
                PaymentWorkflowStatus.CANCELED.ToString(),

                // Estados de procesamiento en curso
                PaymentWorkflowStatus.INPROCCESS.ToString(),
                PaymentWorkflowStatus.START_CONFIRM.ToString(),
                PaymentWorkflowStatus.START_CANCEL.ToString(),

                // Estados de creación temprana (incompletos)
                PaymentWorkflowStatus.START_CREATE.ToString(),
                PaymentWorkflowStatus.CREATE_ORDER.ToString(),
                PaymentWorkflowStatus.EXECUTE_ORDER.ToString()
            };

            if (estadosEvitar.Contains(pwDeferredTransaction.Status))
                // Ya está siendo procesada, finalizó o se encuentra en un estado inválido para cobro.
                return null;

            pwDeferredTransaction.DeferredAmountFinal = amountFinal;
            pwDeferredTransaction.Status = PaymentWorkflowStatus.INPROCCESS.ToString();

            return await this._aplicationRepository.UpdateEntityNotTrackingAsync(pwDeferredTransaction);
        }

        private void UpdateUserStatus(long userId, string moduleName, bool status, string description)
        {
            var blockUserRequest = SetCommonClass.SetCustomerBlockRequest(userId, status, description, moduleName);
            this._backGroundWorkerBusiness.TaskBackGroundWorker(async scopedProvider =>
            {
                var customerBlock = scopedProvider.GetRequiredService<ICustomerBlockBusiness>();
                await customerBlock.CustomerBlockAsync(blockUserRequest);
            });
        }

        private async Task<bool> GetPendingPayment(string cognitoUserId)
        {
            Expression<Func<PWDeferredTransaction, bool>> query = pwDeferredTransaction => pwDeferredTransaction.CognitoUserId == cognitoUserId &&
                                                                                           !pwDeferredTransaction.DirectCancel &&
                                                                                             ((pwDeferredTransaction.Status.Contains("ERROR_CANCELED") ||
                                                                                                pwDeferredTransaction.Status.Contains("ERROR_CONFIRMED")) ||
                                                                                                 (!string.IsNullOrEmpty(pwDeferredTransaction.MaasAppIdParent) &&
                                                                                                 (
                                                                                                    pwDeferredTransaction.Status.Contains("ERROR_CREATE_TRANSACTION") ||
                                                                                                    pwDeferredTransaction.Status.Contains("ERROR_CREATE_ORDER") ||
                                                                                                    pwDeferredTransaction.Status.Contains("ERROR_EXECUTE_ORDER") ||
                                                                                                    pwDeferredTransaction.Status.Contains("REFUSED")

                                                                                                 )));

            var lstDeferredTransactionPending = await _aplicationRepository.GetToListAsync(query);

            if (lstDeferredTransactionPending.Count == 0)
                return false;

            return true;
        }

        private async Task<DeferredWorkFlowPaymentResponseDto> ProcessNewAmountDirectAsync(DeferredWorkFlowPaymentRequestDto model,
                                                                                           DeferredPaymentPendingModel executeOrder,
                                                                                           decimal nuevoMonto,
                                                                                           string additionalData,
                                                                                           string moduleName,
                                                                                           string originalTransactionId = "",
                                                                                           string maasAppParentId = "")
        {
            var ipStaticColombia = Utilities.RandomColombiaBogotaIPv4();
            var newOrderRequest = new DeferredWorkFlowRequestDto
            {
                cognitoUserId = model.cognitoUserId,
                pwCustomerCardId = executeOrder.PwCustomerCardId,
                ip = ipStaticColombia,
                amount = nuevoMonto.ToString(),
                additionalData = additionalData,
                moduleName = moduleName,
                maasAppParentId = maasAppParentId,
                parentPwTransactionId = originalTransactionId
            };

            var newPaymentDirect = await this._pwWorkFlowDirectBusiness.PWDeferredWorkFlowDirectBussinessAsync(newOrderRequest,
                                                                                                       PaymentWorkflowStatus.COMPLEMENTARY_DEFERRED.ToString());
            if (newPaymentDirect.httpCode >= 400)
                return SetResponse(newPaymentDirect.httpCode, false, newPaymentDirect.httpMessage);


            var confirmOrderResponse = new DeferredWorkFlowPaymentResponseDto()
            {
                httpCode = 200,
                statusRequest = true,
                httpMessage = PaymentWorkflowStatus.SUCCESS.ToString(),
            };

            PWTransaction pWTransaction = null;
            if (!string.IsNullOrEmpty(originalTransactionId))
            {
                pWTransaction = await UpdatePwTransactionParentAsync(originalTransactionId, newPaymentDirect.data.transactionId);
                if (pWTransaction == null)
                    return SetResponse(404, false, "No se pudo actualizar la transacción padre");
            }

            var transactionStatus = newPaymentDirect.httpCode >= 400 ? PaymentWorkflowStatus.PENDING_CONFIRMATION.ToString() : PaymentWorkflowStatus.SUCCESS.ToString();
            var transactions = SetInfoTransactionResponse(newPaymentDirect.data.transactionId, pWTransaction.MaasAppId, nuevoMonto, transactionStatus, newPaymentDirect.data.order_uuid);

            confirmOrderResponse.data = new DeferredWorkFlowPaymentResponse { transactions = transactions };

            return confirmOrderResponse;
        }

        #endregion

    }

}