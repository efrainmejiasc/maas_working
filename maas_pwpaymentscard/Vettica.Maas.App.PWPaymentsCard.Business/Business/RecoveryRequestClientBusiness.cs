using AutoMapper;
using Newtonsoft.Json;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskPaymentsDeferred.IApplication;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class RecoveryRequestClientBusiness : IRecoveryRequestClientBusiness
    {
        private readonly IMapper _mapper;
        private readonly IPWPaymentBusiness _pwPaymentBusiness;
        private readonly IJobMonitorBusiness _jobMonitorBusiness;
        private readonly EnvironmentVariables _environmentVariables;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly ITaskRecoveryPaymentHelper _taskRecoveryPaymentHelper;
        private readonly IPWCancelDeferredOrderBusiness _pwCancelDeferredOrderBusiness;
        private readonly IPWConfirmDeferredOrderBusiness _pwConfirmDeferredOrderBusiness;
        public RecoveryRequestClientBusiness(IMapper mapper,
                                             IPWPaymentBusiness pwPaymentBusiness,
                                             IJobMonitorBusiness jobMonitorBusiness,
                                             EnvironmentVariables environmentVariables,
                                             IAplicationRepository aplicationRepository,
                                             ITaskRecoveryPaymentHelper taskRecoveryPaymentHelper,
                                             IPWCancelDeferredOrderBusiness pwCancelDeferredOrderBusiness,
                                             IPWConfirmDeferredOrderBusiness pwConfirmDeferredOrderBusiness)
        {
            this._mapper = mapper;
            this._pwPaymentBusiness = pwPaymentBusiness;
            this._jobMonitorBusiness = jobMonitorBusiness;
            this._environmentVariables = environmentVariables;
            this._aplicationRepository = aplicationRepository;
            this._taskRecoveryPaymentHelper = taskRecoveryPaymentHelper;
            this._pwCancelDeferredOrderBusiness = pwCancelDeferredOrderBusiness;
            this._pwConfirmDeferredOrderBusiness = pwConfirmDeferredOrderBusiness;
        }

        public async Task<RecoveryRequestClientResponseDto> RecoveryRequestClientAsync(RecoveryRequestClientRequestDto model)
        {
            if (model == null || !model.data.Any())
                return SetResponse(400, false, "El modelo de entrada es nulo o no contiene datos.");

            if (await IsJobRunningAsync("JobPWTaskRecoveryPayment"))
                return SetResponse(409, false, "Existe un proceso ejecutandose en segundo plano.");
            else if (!IsWindowBeforeTwoMinutes())
                return SetResponse(409, false, "Restriccion de ventana de tiempo.");

            var modules = await RetrieveModulePaymentMethodCardAsync();

            var lstResponse = new List<RecoveryRequestClientResponse>();
            foreach (var item in model.data)
            {
                var pwDeferredTransaction = await GetPWDeferredTransactionAsync(item.pwDeferredTransactionId);
                if (pwDeferredTransaction == null)
                {
                    lstResponse.Add(SetRecoveryRequestClientResponse(item.pwDeferredTransactionId,
                                                                     string.Empty,
                                                                     string.Empty,
                                                                     404,
                                                                     "El registro no existe en DB"));
                    continue;
                }
                else
                {
                    if (!IsValidForRecovery(pwDeferredTransaction))
                    {
                        lstResponse.Add(SetRecoveryRequestClientResponse(item.pwDeferredTransactionId,
                                                                         pwDeferredTransaction.MaasAppId,
                                                                         pwDeferredTransaction.MaasAppIdParent,
                                                                         422,
                                                                         "El registro existe en DB pero tiene datos inválidos"));
                        continue;
                    }


                    var typeCard = modules.FirstOrDefault(x => x.ModuleName == pwDeferredTransaction.ModuleName).OnlyCredit ? "c" : "d";
                    var customerCards = await this._taskRecoveryPaymentHelper.RetrieveCustomerCards(new List<PWDeferredTransaction> { pwDeferredTransaction }, typeCard);
                    if (customerCards == null || !customerCards.Any())
                    {
                        lstResponse.Add(SetRecoveryRequestClientResponse(item.pwDeferredTransactionId,
                                                                         pwDeferredTransaction.MaasAppId,
                                                                         pwDeferredTransaction.MaasAppIdParent,
                                                                         404,
                                                                         "No se encontraron tarjetas asociadas al usuario."));
                        continue;
                    }

                    var card = GetCardUserToPayment(customerCards, pwDeferredTransaction.ModuleName);
                    if (card == null)
                    {
                        lstResponse.Add(SetRecoveryRequestClientResponse(item.pwDeferredTransactionId,
                                                                         pwDeferredTransaction.MaasAppId,
                                                                         pwDeferredTransaction.MaasAppIdParent,
                                                                         404,
                                                                         "No se encontró una tarjeta válida para el pago."));
                        continue;
                    }

                    var brand = !string.IsNullOrEmpty(card.PwResponseBrand) ? card.PwResponseBrand : string.Empty;

                    var transactionsPayment = new List<RecoveryRequestClientResponse>();

                    if (this._jobMonitorBusiness.IsDeferredValid(pwDeferredTransaction.CreateDate, brand))
                    {
                        transactionsPayment = await ProcessDeferredTransactionAsync(pwDeferredTransaction, card);
                    }
                    else
                    {
                        transactionsPayment = await ProcessDeferredTransactionExpiredAsync(pwDeferredTransaction, card);
                    }

                    lstResponse.AddRange(transactionsPayment);
                }
            }

            lstResponse = UpdateStatusConfirmed(lstResponse);
            var response = new RecoveryRequestClientResponseDto()
            {
                httpCode = 200,
                statusRequest = true,
                moreInformation = "Proceso completado con exito.",
                data = new List<RecoveryRequestClientResponse>(lstResponse)
            };


            return response;
        }

        #region METODOS_PRIVADOS

        public async Task<List<RecoveryRequestClientResponse>> ProcessDeferredTransactionExpiredAsync(PWDeferredTransaction item,
                                                                                                      PWCustomerCardResponse cardToPay)
        {
            PWDeferredTransaction newPwDeferredtransaction = null;
            RecoveryRequestClientResponse responseProccess = null;
            var lstResponseProccess = new List<RecoveryRequestClientResponse>();

            // CASO 1 : MontoInicial <= MontoFinal
            if (item.DeferredAmount <= item.DeferredAmountFinal)
            {
                if (item.Status.Contains(PaymentWorkflowStatus.ERROR_CONFIRMED.ToString()))
                {
                    newPwDeferredtransaction = await TryPaymentOperationAsync(item,
                                                                              cardToPay,
                                                                              Convert.ToDecimal(item.DeferredAmountFinal),
                                                                              "CANCELED_INSERT_EXPIRED_1");

                    if (newPwDeferredtransaction.Status.Contains(PaymentWorkflowStatus.CONFIRMED.ToString()))
                    {
                        await this._taskRecoveryPaymentHelper.RestartCustomerBlock(newPwDeferredtransaction);
                        item.Status = PaymentWorkflowStatus.CANCELED.ToString();
                        responseProccess = SetResponseByRecovery(item, newPwDeferredtransaction);
                        lstResponseProccess.Add(responseProccess);
                        return lstResponseProccess;
                    }

                    responseProccess = SetResponseByRecovery(item, null);
                    lstResponseProccess.Add(responseProccess);
                }
                else if ((!string.IsNullOrEmpty(item.MaasAppIdParent)))
                {
                    newPwDeferredtransaction = await TryPaymentOperationAsync(item,
                                                                           cardToPay,
                                                                           Convert.ToDecimal(item.DeferredAmountFinal),
                                                                           "CANCELED_INSERT_EXPIRED_2");

                    if (newPwDeferredtransaction.Status.Contains(PaymentWorkflowStatus.CONFIRMED.ToString()))
                    {
                        await this._taskRecoveryPaymentHelper.RestartCustomerBlock(newPwDeferredtransaction);
                        item.Status = PaymentWorkflowStatus.CANCELED.ToString();
                        responseProccess = SetResponseByRecovery(item, newPwDeferredtransaction);
                        lstResponseProccess.Add(responseProccess);
                        return lstResponseProccess;
                    }

                    responseProccess = SetResponseByRecovery(item, null);
                    lstResponseProccess.Add(responseProccess);
                }
            }
            // CASO 2 : MontoInicial > MontoFinal
            else if (item.DeferredAmount > item.DeferredAmountFinal)
            {
                if (item.Status.Contains(PaymentWorkflowStatus.ERROR_CANCELED.ToString()))
                {
                    newPwDeferredtransaction = await TryPaymentOperationAsync(item,
                                                                              cardToPay,
                                                                              Convert.ToDecimal(item.DeferredAmountFinal),
                                                                              "INSERT");
                    if (newPwDeferredtransaction.Status.Contains(PaymentWorkflowStatus.CONFIRMED.ToString()))
                    {
                        item.Status = PaymentWorkflowStatus.CANCELED.ToString();
                        await this._aplicationRepository.UpdateEntityNotTrackingAsync(item);
                        await this._taskRecoveryPaymentHelper.RestartCustomerBlock(newPwDeferredtransaction);
                        responseProccess = SetResponseByRecovery(item, newPwDeferredtransaction);
                        lstResponseProccess.Add(responseProccess);
                    }
                }
            }

            return lstResponseProccess;
        }

        public async Task<List<RecoveryRequestClientResponse>> ProcessDeferredTransactionAsync(PWDeferredTransaction item,
                                                                                               PWCustomerCardResponse cardToPay)
        {
            PWDeferredTransaction newPwDeferredtransaction = null;
            RecoveryRequestClientResponse responseProccess = null;
            var lstResponseProccess = new List<RecoveryRequestClientResponse>();

            // CASO 1 : MontoInicial = MontoFinal
            if (item.DeferredAmount == item.DeferredAmountFinal)
            {
                if (item.Status.Contains(PaymentWorkflowStatus.ERROR_CONFIRMED.ToString()))
                {
                    //Intento de confirmar preautorizado
                    item = await TryConfirmDeferredTransactionAsync(item, cardToPay, Convert.ToDecimal(item.DeferredAmountFinal));
                    if (item.Status.Contains(PaymentWorkflowStatus.CONFIRMED.ToString()))
                    {
                        await this._aplicationRepository.UpdateEntityNotTrackingAsync(item);
                        await this._taskRecoveryPaymentHelper.RestartCustomerBlock(item);
                    }

                    responseProccess = SetResponseByRecovery(item, null);
                    lstResponseProccess.Add(responseProccess);
                }
                else if (!string.IsNullOrEmpty(item.MaasAppIdParent))
                {
                    //Intento de ejecucion de debito directo por MontoFinal
                    newPwDeferredtransaction = await TryPaymentOperationAsync(item,
                                                                              cardToPay,
                                                                              Convert.ToDecimal(item.DeferredAmountFinal),
                                                                              "CANCELED_INSERT");

                    if (newPwDeferredtransaction.Status.Contains(PaymentWorkflowStatus.CONFIRMED.ToString()))
                    {
                        await this._taskRecoveryPaymentHelper.RestartCustomerBlock(newPwDeferredtransaction);
                        item.Status = PaymentWorkflowStatus.CANCELED.ToString();
                        responseProccess = SetResponseByRecovery(item, newPwDeferredtransaction);
                        lstResponseProccess.Add(responseProccess);
                        return lstResponseProccess;
                    }

                    responseProccess = SetResponseByRecovery(item, null);
                    lstResponseProccess.Add(responseProccess);
                }
            }
            // CASO 2 : MontoInicial < MontoFinal
            else if (item.DeferredAmount < item.DeferredAmountFinal)
            {
                if (item.Status.Contains(PaymentWorkflowStatus.ERROR_CONFIRMED.ToString()))
                {
                    //Intento de confirmar preautorizado
                    item = await TryConfirmDeferredTransactionAsync(item, cardToPay, item.DeferredAmount);
                    if (item.Status.Contains(PaymentWorkflowStatus.CONFIRMED.ToString()))
                    {
                        await this._aplicationRepository.UpdateEntityNotTrackingAsync(item);
                        //Intento de ejecucion de debito directo por la diferencia MontoFinal - MontoInicial
                        var amountDebit = Convert.ToDecimal(item.DeferredAmountFinal - item.DeferredAmount);
                        newPwDeferredtransaction = await TryPaymentOperationAsync(item,
                                                                                  cardToPay,
                                                                                  amountDebit,
                                                                                  "INSERT");
                        responseProccess = SetResponseByRecovery(item, newPwDeferredtransaction);
                        lstResponseProccess.Add(responseProccess);
                        return lstResponseProccess;
                    }

                    responseProccess = SetResponseByRecovery(item, null);
                    lstResponseProccess.Add(responseProccess);
                }
            }
            // CASO 3 : MontoInicial > MontoFinal
            else if (item.DeferredAmount > item.DeferredAmountFinal)
            {
                if (item.Status.Contains(PaymentWorkflowStatus.ERROR_CANCELED.ToString()))
                {
                    //Intentar la cancelacion del Monto Inicial
                    item = await TryCancelDeferredTransactionAsync(item);
                    if (item.Status == PaymentWorkflowStatus.CANCELED_REQUEST_CLIENT.ToString())
                    {
                        await this._aplicationRepository.UpdateEntityNotTrackingAsync(item);

                        // Y luego intentar el nuevo debito directo por MontoFinal
                        await Task.Delay(TimeSpan.FromSeconds(this._environmentVariables.DelayAfterCanceled));
                        newPwDeferredtransaction = await TryPaymentOperationAsync(item,
                                                                                  cardToPay,
                                                                                  Convert.ToDecimal(item.DeferredAmountFinal),
                                                                                  "INSERT");
                        if (newPwDeferredtransaction.Status.Contains(PaymentWorkflowStatus.CONFIRMED.ToString()))
                        {
                            await this._taskRecoveryPaymentHelper.RestartCustomerBlock(newPwDeferredtransaction);
                            responseProccess = SetResponseByRecovery(item, newPwDeferredtransaction);
                            lstResponseProccess.Add(responseProccess);
                        }
                        else
                        {
                            newPwDeferredtransaction = await this._taskRecoveryPaymentHelper.InsertNewPWDeferredTransactionPendingRecoveryAsyn(item);
                            responseProccess = SetResponseByRecovery(item, newPwDeferredtransaction);
                            lstResponseProccess.Add(responseProccess);

                        }
                    }
                    else
                    {
                        responseProccess = SetResponseByRecovery(item, null);
                        lstResponseProccess.Add(responseProccess);
                    }
                }
            }

            return lstResponseProccess;
        }

        private RecoveryRequestClientResponse SetResponseByRecovery(PWDeferredTransaction old,
                                                                    PWDeferredTransaction neww)
        {
            var response = new RecoveryRequestClientResponse();
            response.details = new List<TransactionsDetailsResponse>();
            response.pwDeferredTransactionIdRequest = old.PwDeferredTransactionId;
            response.maasAppIdRequest = old.MaasAppId;
            response.maasAppIdParentRequest = old.MaasAppIdParent;

            var oldItem = this._mapper.Map<TransactionsDetailsResponse>(old);
            var newItem = this._mapper.Map<TransactionsDetailsResponse>(neww);

            oldItem.code = oldItem.status.Contains(PaymentWorkflowStatus.CONFIRMED.ToString()) || oldItem.status.Contains(PaymentWorkflowStatus.CANCELED.ToString()) ? 200 : 402;
            oldItem.message = oldItem.code == 200 ? "OK" : "PENDING";

            response.details.Add(oldItem);
            if (newItem != null)
            {
                newItem.code = newItem.status.Contains(PaymentWorkflowStatus.CONFIRMED.ToString()) ? 200 : 402;
                newItem.message = newItem.status.Contains(PaymentWorkflowStatus.CONFIRMED.ToString()) ? "OK" : "PENDING";
                response.details.Add(newItem);
            }

            response.amountDebit = response.details.Where(x => x != null && x.deferredAmountDebit.HasValue &&
                                                          x.status.Contains(PaymentWorkflowStatus.CONFIRMED.ToString()))
                                                   .Sum(x => x.deferredAmountDebit.Value);
            return response;

        }

        private async Task<PWDeferredTransaction> TryConfirmDeferredTransactionAsync(PWDeferredTransaction item, PWCustomerCardResponse cardToPay, decimal amountDebit)
        {
            var order = await RetrieveExecuteOrderTcClient(item.PwResponseTransactionId);
            var order_uuid = order.OrderUuid;
            var confirmRequest = GeneratorRequestConfirm(item, order_uuid);
            var confirmResponse = await this._pwConfirmDeferredOrderBusiness.ConfirmDeferredOrderBusinessAsync(confirmRequest);

            if (confirmResponse.httpCode == 200)
            {
                item.Status = PaymentWorkflowStatus.CONFIRMED_REQUEST_CLIENT.ToString();
                item.StatusOK = true;
                item.Confirm = true;
                item.ConfirmationDate = DateTime.Now;
                item.Order_Uuid = order_uuid;
                item.DeferredAmountDebit = amountDebit;
                if (item.DeferredAmount == item.DeferredAmountFinal)
                    item.DeferredAmountDifference = 0;
                else if (item.DeferredAmount > item.DeferredAmountFinal)
                    item.DeferredAmountDifference = item.DeferredAmount - item.DeferredAmountFinal;
                else if (item.DeferredAmount < item.DeferredAmountFinal)
                    item.DeferredAmountDifference = item.DeferredAmountFinal - item.DeferredAmount;
            }

            return item;
        }

        public async Task<PWDeferredTransaction> TryCancelDeferredTransactionAsync(PWDeferredTransaction item)
        {
            var request = await GeneratorRequestCancelRetry(item);
            var response = await this._pwCancelDeferredOrderBusiness.CancelDeferredOrderBusinessAsync(request);

            if (response.httpCode == 200)
            {
                item.Status = PaymentWorkflowStatus.CANCELED_REQUEST_CLIENT.ToString();
                item.StatusOK = true;
                item.Cancel = true;
                item.ConfirmationDate = DateTime.Now;
                item.DeferredAmountDebit = 0M;
                item.Order_Uuid  = request.order_uuid;
                item.ConfirmationDate = DateTime.Now;
            }

            return item;
        }

        private async Task<PWDeferredTransaction> TryPaymentOperationAsync(PWDeferredTransaction item,
                                                                           PWCustomerCardResponse cardToPay,
                                                                           decimal amountDebit,
                                                                           string type)
        {

            var paymentRequest = this._taskRecoveryPaymentHelper.GeneratorOperationPaymentRequest(item, cardToPay.PwCustomerCardId, amountDebit);

            var  paymentResponse = await this._pwPaymentBusiness.PaymentBusinessAsync(paymentRequest);

            if (paymentResponse.httpCode == 200 && paymentResponse.statusRequest)
            {
                if (type == "UPDATE")
                {
                    item.MaasAppId = paymentResponse.Data.MaasAppId;
                    item.DeferredAmountDebit = item.DeferredAmountFinal;
                    item.Status = PaymentWorkflowStatus.CONFIRMED_RECOVERY.ToString();
                    item.StatusOK = true;
                    item.Confirm = true;
                    item.ConfirmationDate = DateTime.Now;
                    item.PwResponseTransactionId = paymentResponse.Data.TransactionId;
                    item.PwCustomerCardId = cardToPay.PwCustomerCardId;
                    if (item.DeferredAmount == item.DeferredAmountFinal)
                        item.DeferredAmountDifference = 0;
                    else if (item.DeferredAmount > item.DeferredAmountFinal)
                        item.DeferredAmountDifference = item.DeferredAmount - item.DeferredAmountFinal;
                    else if (item.DeferredAmount < item.DeferredAmountFinal)
                        item.DeferredAmountDifference = item.DeferredAmountFinal - item.DeferredAmount;

                    await this._aplicationRepository.UpdateEntityNotTrackingAsync(item);

                    return item;
                }
                else if (type == "INSERT")
                {
                    var newDeferredTransation = this._taskRecoveryPaymentHelper.GeneratorPWDeferredTransaction(item.CognitoUserId,
                                                                               paymentResponse.Data.MaasAppId,
                                                                               item.MaasAppId,
                                                                               paymentRequest.amount,
                                                                               paymentRequest.amount,
                                                                               0M,
                                                                               paymentRequest.amount,
                                                                               PaymentWorkflowStatus.CONFIRMED_REQUEST_CLIENT.ToString(),
                                                                               true,
                                                                               true,
                                                                               false,
                                                                               DateTime.Now,
                                                                               DateTime.Now,
                                                                               cardToPay.PwCustomerCardId,
                                                                               item.ModuleName,
                                                                               paymentResponse.Data.TransactionId,
                                                                               item.PwResponseTransactionId,
                                                                               false,
                                                                               paymentResponse.Data.Order_Uuid);

                    await this._aplicationRepository.InsertAsync(newDeferredTransation);

                    return newDeferredTransation;
                }
                else if (type == "CANCELED_INSERT")
                {

                    await UpdatePWDeferredTransaction(item.MaasAppId, PaymentWorkflowStatus.CANCELED.ToString());

                    var newDeferredTransation = this._taskRecoveryPaymentHelper.GeneratorPWDeferredTransaction(item.CognitoUserId,
                                                                               paymentResponse.Data.MaasAppId,
                                                                               //item.MaasAppId,
                                                                               item.MaasAppIdParent,
                                                                               paymentRequest.amount,
                                                                               paymentRequest.amount,
                                                                               0M,
                                                                               paymentRequest.amount,
                                                                               PaymentWorkflowStatus.CONFIRMED_REQUEST_CLIENT.ToString(),
                                                                               true,
                                                                               true,
                                                                               false,
                                                                               DateTime.Now,
                                                                               DateTime.Now,
                                                                               cardToPay.PwCustomerCardId,
                                                                               item.ModuleName,
                                                                               paymentResponse.Data.TransactionId,
                                                                               item.PwResponseTransactionId,
                                                                               false,
                                                                               paymentResponse.Data.Order_Uuid);

                    await this._aplicationRepository.InsertAsync(newDeferredTransation);
                    return newDeferredTransation;
                }
                else if (type == "CANCELED_INSERT_EXPIRED_1")
                {

                    await UpdatePWDeferredTransaction(item.MaasAppId, PaymentWorkflowStatus.CANCELED.ToString());

                    var newDeferredTransation = this._taskRecoveryPaymentHelper.GeneratorPWDeferredTransaction(item.CognitoUserId,
                                                                               paymentResponse.Data.MaasAppId,
                                                                               item.MaasAppId,  //item.MaasAppIdParent,
                                                                               paymentRequest.amount,
                                                                               paymentRequest.amount,
                                                                               0M,
                                                                               paymentRequest.amount,
                                                                               PaymentWorkflowStatus.CONFIRMED_REQUEST_CLIENT.ToString(),
                                                                               true,
                                                                               true,
                                                                               false,
                                                                               DateTime.Now,
                                                                               DateTime.Now,
                                                                               cardToPay.PwCustomerCardId,
                                                                               item.ModuleName,
                                                                               paymentResponse.Data.TransactionId,
                                                                               item.PwResponseTransactionId,
                                                                               false,
                                                                               paymentResponse.Data.Order_Uuid);

                    await this._aplicationRepository.InsertAsync(newDeferredTransation);
                    return newDeferredTransation;
                }
                else if (type == "CANCELED_INSERT_EXPIRED_2")
                {

                    await UpdatePWDeferredTransaction(item.MaasAppId, PaymentWorkflowStatus.CANCELED.ToString());

                    var newDeferredTransation = this._taskRecoveryPaymentHelper.GeneratorPWDeferredTransaction(item.CognitoUserId,
                                                                               paymentResponse.Data.MaasAppId,
                                                                               item.MaasAppIdParent,  //item.MaasAppIdParent original,
                                                                               paymentRequest.amount,
                                                                               paymentRequest.amount,
                                                                               0M,
                                                                               paymentRequest.amount,
                                                                               PaymentWorkflowStatus.CONFIRMED_REQUEST_CLIENT.ToString(),
                                                                               true,
                                                                               true,
                                                                               false,
                                                                               DateTime.Now,
                                                                               DateTime.Now,
                                                                               cardToPay.PwCustomerCardId,
                                                                               item.ModuleName,
                                                                               paymentResponse.Data.TransactionId,
                                                                               item.PwResponseTransactionId,
                                                                               false,
                                                                               paymentResponse.Data.Order_Uuid);

                    await this._aplicationRepository.InsertAsync(newDeferredTransation);
                    return newDeferredTransation;
                }
                else if (type == "CONFIRMED_INSERT")
                {

                    await UpdatePWDeferredTransaction(item.MaasAppId, PaymentWorkflowStatus.CONFIRMED.ToString());

                    var newDeferredTransation = this._taskRecoveryPaymentHelper.GeneratorPWDeferredTransaction(item.CognitoUserId,
                                                                               paymentResponse.Data.MaasAppId,
                                                                               item.MaasAppId,
                                                                               paymentRequest.amount,
                                                                               paymentRequest.amount,
                                                                               0M,
                                                                               paymentRequest.amount,
                                                                               PaymentWorkflowStatus.CONFIRMED_REQUEST_CLIENT.ToString(),
                                                                               true,
                                                                               true,
                                                                               false,
                                                                               DateTime.Now,
                                                                               DateTime.Now,
                                                                               cardToPay.PwCustomerCardId,
                                                                               item.ModuleName,
                                                                               paymentResponse.Data.TransactionId,
                                                                               item.PwResponseTransactionId,
                                                                               false,
                                                                               paymentResponse.Data.Order_Uuid);

                    await this._aplicationRepository.InsertAsync(newDeferredTransation);
                    return newDeferredTransation;
                }
            }

            return item;
        }

        private async Task<PWDeferredTransaction> UpdatePWDeferredTransaction(string maasAppId, string status)
        {
            Expression<Func<PWDeferredTransaction, bool>> query = let => let.MaasAppId == maasAppId;
            var deferredTransaction = await _aplicationRepository.GetFirstOrDefaultAsync(query);
            if (deferredTransaction != null)
            {
                deferredTransaction.Status = status;
                deferredTransaction.StatusOK = true;
                if (status == PaymentWorkflowStatus.CONFIRMED_REQUEST_CLIENT.ToString())
                    deferredTransaction.Confirm = true;
                else if (status.Contains(PaymentWorkflowStatus.CANCELED.ToString(), StringComparison.OrdinalIgnoreCase))
                    deferredTransaction.Cancel = true;

                deferredTransaction.ConfirmationDate = DateTime.Now;

                await this._aplicationRepository.UpdateEntityNotTrackingAsync(deferredTransaction);
            }

            return deferredTransaction;
        }


        private async Task<CancelDeferredOrderRequestDto> GeneratorRequestCancelRetry(PWDeferredTransaction deferredCancelToRetry)
        {
            var order = await RetrieveExecuteOrderTcClient(deferredCancelToRetry.PwResponseTransactionId);
            if (order == null)
                return null;

            var retryRequest = new CancelDeferredOrderRequestDto
            {
                cognitoUserId = deferredCancelToRetry.CognitoUserId,
                reference = deferredCancelToRetry.PwResponseTransactionId,
                order_uuid = order.OrderUuid,
                directCancel = deferredCancelToRetry.DirectCancel
            };

            return retryRequest;
        }

        private async Task<PWExecuteOrderTcClient> RetrieveExecuteOrderTcClient(string pwResponseTransactionId)
        {
            if (string.IsNullOrEmpty(pwResponseTransactionId))
                return null;

            Expression<Func<PWExecuteOrderTcClient, bool>> query = pwExecuteOrder =>
                                                                   pwExecuteOrder.PwResponseTransactionId == pwResponseTransactionId;

            return await _aplicationRepository.GetFirstOrDefaultAsync(query);
        }


        private static ConfirmDeferredOrderRequestDto GeneratorRequestConfirm(PWDeferredTransaction pWDeferredTransaction,
                                                                              string orderUuuid)
        {
            var confirmRequest = new ConfirmDeferredOrderRequestDto
            {
                cognitoUserId = pWDeferredTransaction.CognitoUserId,
                reference = pWDeferredTransaction.PwResponseTransactionId,
                order_uuid = orderUuuid

            };

            return confirmRequest;
        }


        private async Task<PWDeferredTransaction> GetPWDeferredTransactionAsync(int pwDeferredTransactionId)
        {
            Expression<Func<PWDeferredTransaction, bool>> ex = e => e.PwDeferredTransactionId == pwDeferredTransactionId &&
                                                                   !e.DirectCancel &&
                                                                  (
                                                                     e.Status.Contains("ERROR_CONFIRMED") ||
                                                                     e.Status.Contains("ERROR_CANCELED") ||
                                                                    ((e.Status.Contains("ERROR") || e.Status.Contains("REFUSED")) && !string.IsNullOrEmpty(e.MaasAppIdParent)
                                                                  ));
            return await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
        }

        private RecoveryRequestClientResponse SetRecoveryRequestClientResponse(int pwDeferredTransactionIdRequest,
                                                                               string maasAppIdRequest,
                                                                               string maasAppIdParentRequest,
                                                                               int code,
                                                                               string message = "",
                                                                               int pwDeferredTransactionIdResponse = 0,
                                                                               string? maasAppId = null,
                                                                               string? maasAppIdParent = null)
        {
            var result = new RecoveryRequestClientResponse()
            {
                pwDeferredTransactionIdRequest = pwDeferredTransactionIdRequest,
                maasAppIdRequest = maasAppIdRequest,
                maasAppIdParentRequest = maasAppIdParentRequest,
                details = new List<TransactionsDetailsResponse>()
                {   new TransactionsDetailsResponse
                      {
                          pwDeferredTransactionId = pwDeferredTransactionIdResponse,
                          maasAppId = maasAppId,
                          maasAppIdParent = maasAppIdParent,
                          code = code ,
                          message =  message
                 }

                }
            };

            return result;
        }

        private RecoveryRequestClientResponseDto SetResponse(int httpCode,
                                                             bool statusRequest,
                                                             string moreInformation,
                                                             List<RecoveryRequestClientResponse> data = null)
        {
            return new RecoveryRequestClientResponseDto()
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation,
                data = data
            };
        }

        private bool IsValidForRecovery(PWDeferredTransaction recovery)
        {
            if (recovery.DeferredAmount <= 0)
                return false;

            if (!recovery.DeferredAmountFinal.HasValue || recovery.DeferredAmountFinal <= 0)
                return false;

            return true;
        }

        private async Task<List<ModulePaymentMethodCard>> RetrieveModulePaymentMethodCardAsync()
        {
            Expression<Func<ModulePaymentMethodCard, bool>> queryModulePaymentMethodCard = modulePMC => modulePMC.Enabled;
            return await _aplicationRepository.GetToListAsync(queryModulePaymentMethodCard);
        }

        public static PWCustomerCardResponse GetCardUserToPayment(List<PWCustomerCardResponse> cardsUser,
                                                                   string service)
        {
            // Caso 1: Si sólo hay una tarjeta y es de tipo 'Credito', devolverla directamente
            if (cardsUser.Count == 1 && cardsUser[0].CardType?.Equals(PaymentWorkflowStatus.CREDITO.ToString(), StringComparison.OrdinalIgnoreCase) == true)
                return cardsUser[0];
            else if (cardsUser.Count > 1)
            {
                // 2a: Buscar la primera tarjeta que tenga el módulo dado con ModulePaymentMethodCardId > 0
                var cardToService = cardsUser.FirstOrDefault(card => card.ModuleName?.Equals(service, StringComparison.OrdinalIgnoreCase) == true);
                if (cardToService != null)
                    return cardToService;

                // 2b: Si todas las tarjetas no tienen módulos , Retornar la tarjeta con la fecha de creación más reciente
                bool allModulesEmptyOrInvalid = cardsUser.All(card => card.ModulePaymentMethodCardId == 0);
                if (allModulesEmptyOrInvalid)
                    return cardsUser.OrderByDescending(card => card.CreateDate).FirstOrDefault();
            }

            return null;
        }

        public async Task<bool> IsJobRunningAsync(string jobName)
        {
            return await this._jobMonitorBusiness.IsJobRunningAsync(jobName);
        }

        public bool IsWindowBeforeTwoMinutes()
        {
            return this._jobMonitorBusiness.IsWindowBeforeTwoMinutes();
        }

        public static List<RecoveryRequestClientResponse> UpdateStatusConfirmed(List<RecoveryRequestClientResponse> lstResponse)
        {
            if (lstResponse == null)
                return null;

            if (lstResponse.Count == 0)
                return lstResponse;

            foreach (var response in lstResponse)
            {
                if (response?.details == null) continue;

                foreach (var detail in response.details)
                {
                    if (detail != null && detail.status == PaymentWorkflowStatus.CONFIRMED_REQUEST_CLIENT.ToString())
                    {
                        detail.status = PaymentWorkflowStatus.CONFIRMED.ToString();
                    }
                    else if (detail != null && detail.status == PaymentWorkflowStatus.CANCELED_REQUEST_CLIENT.ToString())
                    {
                        detail.status = PaymentWorkflowStatus.CANCELED.ToString();
                    }
                }
            }

            return lstResponse;
        }

        #endregion
    }
}
