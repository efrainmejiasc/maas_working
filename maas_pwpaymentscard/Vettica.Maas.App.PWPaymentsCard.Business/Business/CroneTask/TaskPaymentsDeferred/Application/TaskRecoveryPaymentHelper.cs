using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskPaymentsDeferred.IApplication;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskPaymentsDeferred.Application
{
    public class TaskRecoveryPaymentHelper : ITaskRecoveryPaymentHelper

    {
        private readonly IPWPaymentBusiness _pwPaymentBusiness;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly ITaskRecoveryPaymentRepository _taskRecoveryPaymentRepository;
        private readonly IPWCancelDeferredOrderBusiness _pwCancelDeferredOrderBusiness;
        private readonly IPWConfirmDeferredOrderBusiness _pwConfirmDeferredOrderBusiness;
        private readonly IMTCreateOnDemandQuotePaymentBusiness _sendNotificationPaymentBusiness;
        private readonly ICustomerBlockBusiness _customerBlockBusiness;
        private readonly EnvironmentVariables _environmentVariables;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBusiness;


        public TaskRecoveryPaymentHelper(IPWPaymentBusiness pwPaymentBusiness,
                                         IAplicationRepository aplicationRepository,
                                         EnvironmentVariables environmentVariables,
                                         ICustomerBlockBusiness customerBlockBusiness,
                                         ITaskRecoveryPaymentRepository taskRecoveryPaymentRepository,
                                         IPWCancelDeferredOrderBusiness pwCancelDeferredOrderBusiness,
                                         IPWConfirmDeferredOrderBusiness pwConfirmDeferredOrderBusiness,
                                         IMTCreateOnDemandQuotePaymentBusiness _sendNotificationPaymentBusiness,
                                         IAppCryptographySecurityBussiness appCryptographySecurityBussiness)
        {
            this._pwPaymentBusiness = pwPaymentBusiness;
            this._environmentVariables = environmentVariables;
            this._aplicationRepository = aplicationRepository;
            this._customerBlockBusiness = customerBlockBusiness;
            this._taskRecoveryPaymentRepository = taskRecoveryPaymentRepository;
            this._pwCancelDeferredOrderBusiness = pwCancelDeferredOrderBusiness;
            this._pwConfirmDeferredOrderBusiness = pwConfirmDeferredOrderBusiness;
            this._appCryptographySecurityBusiness = appCryptographySecurityBussiness;
            this._sendNotificationPaymentBusiness = _sendNotificationPaymentBusiness;
        }


        #region CANCELAR_PREAUTORIZADOS

        public async Task<List<PWDeferredTransaction>> RetrievePwDeferredTransactionDirectCancel(DateTime minCreateDate,
                                                                                                  DateTime maxCreateDate,
                                                                                                  List<string> lstModuleName)
        {
            // 1. Calculamos la fecha y hora límite (hace exactamente 10 minutos)
            // 2. NUEVA CONDICIÓN: La fecha de creación debe ser anterior al límite de tiempo
            DateTime limiteTiempo = DateTime.Now.AddMinutes(-10);

            Expression<Func<PWDeferredTransaction, bool>> query = pwDeferredTransaction =>
                                                                  pwDeferredTransaction.Status.Contains("ERROR_CANCELED") &&
                                                                  pwDeferredTransaction.CreateDate.Date >= minCreateDate.Date &&
                                                                  pwDeferredTransaction.CreateDate.Date <= maxCreateDate.Date &&
                                                                  pwDeferredTransaction.DirectCancel &&
                                                                  lstModuleName.Contains(pwDeferredTransaction.ModuleName.ToLower()) &&
                                                                  pwDeferredTransaction.CreateDate <= limiteTiempo;

            return await _aplicationRepository.GetToListAsync(query);
        }

        public async Task<List<PWCustomerCardResponse>> RetrieveCustomerCards(List<PWDeferredTransaction> transactions, string typeCard = "c")
        {
            var cognitosUserIds = transactions.GroupBy(r => r.CognitoUserId)
                                              .Select(g => g.Key)
                                              .ToList();

            return await this._taskRecoveryPaymentRepository.GetListModuleCardClientAsync(cognitosUserIds, typeCard);
        }


        public async Task<PWDeferredTransaction> TryCancelDeferredTransactionAsync(PWDeferredTransaction item,
                                                                                   List<PWDeferredTransaction> listPWDeferredTransaction)
        {
            var request = await GeneratorRequestCancelRetry(item);
            if (request == null)
            {
                Console.WriteLine($"TryCancelDeferredTransactionAsync: El parametro OrderUuid no puede ser vacio: {JsonConvert.SerializeObject(item)}");
                return null;
            }

            var response = await this._pwCancelDeferredOrderBusiness.CancelDeferredOrderBusinessAsync(request);

            if (response.httpCode == 200)
            {
                var modifiedIndex = listPWDeferredTransaction.FindIndex(r => r.MaasAppId == item.MaasAppId);
                if (modifiedIndex != -1)
                {
                    var transaction = listPWDeferredTransaction[modifiedIndex];
                    transaction.Status = transaction.DirectCancel ? PaymentWorkflowStatus.CANCELED.ToString() : PaymentWorkflowStatus.CANCELED_TASK.ToString();
                    transaction.StatusOK = true;
                    transaction.Cancel = true;
                    transaction.ConfirmationDate = DateTime.Now;
                    transaction.DeferredAmountDebit = 0M;
                    return transaction;
                }
            }

            return item;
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

        #endregion


        #region RECOBROS_PREAUTORIZADOS
        public async Task<List<PWDeferredTransaction>> RetrievePwDeferredTransactionRecovery(DateTime minCreateDate,
                                                                                            DateTime maxCreateDate,
                                                                                            List<string> lstModuleName,
                                                                                            DateTime minAgeForToday)
        {



            Expression<Func<PWDeferredTransaction, bool>> query = pwDeferredTransaction =>
                                                                  pwDeferredTransaction.CreateDate >= minCreateDate &&
                                                                  pwDeferredTransaction.CreateDate <= maxCreateDate &&
                                                                 !pwDeferredTransaction.DirectCancel &&
                                                                 lstModuleName.Contains(pwDeferredTransaction.ModuleName.ToLower()) &&
                                                                 (pwDeferredTransaction.CreateDate.Date < DateTime.Today || pwDeferredTransaction.CreateDate <= minAgeForToday) &&
                                                                 (
                                                                 // REGLA ESTRICTA 1: Sin Parent (Transacción Original)
                                                                 (string.IsNullOrEmpty(pwDeferredTransaction.MaasAppIdParent) &&
                                                                 (pwDeferredTransaction.Status.Contains("ERROR_CANCELED") ||
                                                                 pwDeferredTransaction.Status.Contains("ERROR_CONFIRMED"))) ||
                                                                 // REGLA ESTRICTA 2: Con Parent (Reintentos/Hijos)
                                                                 (!string.IsNullOrEmpty(pwDeferredTransaction.MaasAppIdParent) &&
                                                                 (pwDeferredTransaction.Status.Contains("ERROR_CONFIRMED") ||
                                                                  pwDeferredTransaction.Status.Contains("ERROR_CANCELED") ||
                                                                  pwDeferredTransaction.Status.Contains("ERROR_CREATE_TRANSACTION") ||
                                                                  pwDeferredTransaction.Status.Contains("ERROR_CREATE_ORDER") ||
                                                                  pwDeferredTransaction.Status.Contains("ERROR_EXECUTE_ORDER") ||
                                                                  pwDeferredTransaction.Status.Contains("REFUSED")))

                                                                  );
            return await _aplicationRepository.GetToListAsync(query);
        }

        public async Task<PWDeferredTransaction> ProcessDeferredTransactionAsync(PWDeferredTransaction pwRecoveryDeferredTransaction,
                                                                                 List<PWCustomerCardResponse> customerCards)
        {
            if (!IsValidForRecovery(pwRecoveryDeferredTransaction))
            {
                Console.WriteLine($"Recobro no valido: {JsonConvert.SerializeObject(pwRecoveryDeferredTransaction)}");
                return null;
            }

            // CASO 1 : MontoInicial = MontoFinal
            if (pwRecoveryDeferredTransaction.DeferredAmount == pwRecoveryDeferredTransaction.DeferredAmountFinal)
            {
                if (pwRecoveryDeferredTransaction.Status.Contains(PaymentWorkflowStatus.ERROR_CONFIRMED.ToString()))
                {
                    //Intento de confirmar preautorizado
                    pwRecoveryDeferredTransaction = await TryConfirmDeferredTransactionAsync(pwRecoveryDeferredTransaction, customerCards);

                    if (pwRecoveryDeferredTransaction != null)
                    {
                        await RestartCustomerBlock(pwRecoveryDeferredTransaction);
                        if (pwRecoveryDeferredTransaction.ModuleName.ToLower() == "parking")
                        {
                            if (string.IsNullOrEmpty(pwRecoveryDeferredTransaction.MaasAppIdParent))
                                await ProccessToUpdateMSParkingAsync(pwRecoveryDeferredTransaction, pwRecoveryDeferredTransaction.MaasAppId);
                            else
                                await Proccess_ToUpdateMSParkingAsync(pwRecoveryDeferredTransaction);

                            var mtNotificationPayment = await RetrieveMTSendNotificationsPayment(pwRecoveryDeferredTransaction);
                            if (mtNotificationPayment == null)
                                return null;

                            await MTSendNotificationsPaymentAsync(mtNotificationPayment);
                        }
                        else if (pwRecoveryDeferredTransaction.ModuleName.ToLower() == "cabify")
                        {
                            await ProccessToUpdateMSTransportAsync(pwRecoveryDeferredTransaction, pwRecoveryDeferredTransaction.MaasAppId);
                        }
                    }
                }
                else if (!string.IsNullOrEmpty(pwRecoveryDeferredTransaction.MaasAppIdParent))
                {
                    //Intento de ejecucion de debito directo por MontoFinal
                    var newPwDeferredtransaction = await TryPaymentOperationAsync(pwRecoveryDeferredTransaction,
                                                                                  customerCards,
                                                                                  Convert.ToDecimal(pwRecoveryDeferredTransaction.DeferredAmountFinal),
                                                                                  "CANCELED_INSERT");
                    if (newPwDeferredtransaction != null)
                    {
                        await RestartCustomerBlock(newPwDeferredtransaction);
                        if (pwRecoveryDeferredTransaction.ModuleName.ToLower() == "parking")
                        {
                            await ProccessToUpdateMSParkingJerarquiaAsync(newPwDeferredtransaction, pwRecoveryDeferredTransaction.MaasAppIdParent, newPwDeferredtransaction.MaasAppId);
                            var mtNotificationPayment = await RetrieveMTSendNotificationsPaymentJerarquia(pwRecoveryDeferredTransaction);
                            if (mtNotificationPayment == null)
                                return null;
                            await MTSendNotificationsPaymentAsync(mtNotificationPayment);
                        }
                        else if (pwRecoveryDeferredTransaction.ModuleName.ToLower() == "cabify")
                        {
                            await ProccessToUpdateMSTransportAsync(newPwDeferredtransaction, pwRecoveryDeferredTransaction.MaasAppIdParent, newPwDeferredtransaction.MaasAppId);
                        }
                    }
                }

            }
            // CASO 2 : MontoInicial < MontoFinal
            else if (pwRecoveryDeferredTransaction.DeferredAmount < pwRecoveryDeferredTransaction.DeferredAmountFinal)
            {
                if (pwRecoveryDeferredTransaction.Status.Contains(PaymentWorkflowStatus.ERROR_CONFIRMED.ToString()))
                {
                    //Intento de confirmar preautorizado
                    pwRecoveryDeferredTransaction = await TryConfirmDeferredTransactionAsync(pwRecoveryDeferredTransaction, customerCards);
                    if (pwRecoveryDeferredTransaction != null)
                    {
                        //Intento de ejecucion de debito directo por la diferencia MontoFinal - MontoInicial
                        var amountDebit = Convert.ToDecimal(pwRecoveryDeferredTransaction.DeferredAmountFinal - pwRecoveryDeferredTransaction.DeferredAmount);
                        var newPwDeferredtransaction = await TryPaymentOperationAsync(pwRecoveryDeferredTransaction,
                                                                                      customerCards,
                                                                                      amountDebit,
                                                                                      "INSERT");
                        if (newPwDeferredtransaction != null)
                        {
                            await RestartCustomerBlock(newPwDeferredtransaction);
                            if (pwRecoveryDeferredTransaction.ModuleName.ToLower() == "parking")
                            {
                                if (string.IsNullOrEmpty(pwRecoveryDeferredTransaction.MaasAppIdParent))
                                    await ProccessToUpdateMSParkingAsync(newPwDeferredtransaction, pwRecoveryDeferredTransaction.MaasAppId, newPwDeferredtransaction.MaasAppId);
                                else
                                    await Proccess_ToUpdateMSParkingAsync(pwRecoveryDeferredTransaction);

                                var mtNotificationPayment = await RetrieveMTSendNotificationsPayment(newPwDeferredtransaction);
                                if (mtNotificationPayment == null)
                                    return null;
                                await MTSendNotificationsPaymentAsync(mtNotificationPayment);
                            }
                            else if (pwRecoveryDeferredTransaction.ModuleName.ToLower() == "cabify")
                            {
                                await ProccessToUpdateMSTransportAsync(newPwDeferredtransaction, pwRecoveryDeferredTransaction.MaasAppId, newPwDeferredtransaction.MaasAppId);
                            }
                        }
                    }
                }
                else if (!string.IsNullOrEmpty(pwRecoveryDeferredTransaction.MaasAppIdParent))
                {
                    //Intento de ejecucion de debito directo por MontoFinal
                    var newPwDeferredtransaction = await TryPaymentOperationAsync(pwRecoveryDeferredTransaction,
                                                                                  customerCards,
                                                                                  Convert.ToDecimal(pwRecoveryDeferredTransaction.DeferredAmountFinal),
                                                                                  "CONFIRMED_INSERT");
                    if (newPwDeferredtransaction != null)
                    {
                        await RestartCustomerBlock(newPwDeferredtransaction);
                        if (pwRecoveryDeferredTransaction.ModuleName.ToLower() == "parking")
                        {
                            await ProccessToUpdateMSParkingAsync(newPwDeferredtransaction, pwRecoveryDeferredTransaction.MaasAppId, newPwDeferredtransaction.MaasAppId);
                            var mtNotificationPayment = await RetrieveMTSendNotificationsPayment(newPwDeferredtransaction);
                            if (mtNotificationPayment == null)
                                return null;
                            await MTSendNotificationsPaymentAsync(mtNotificationPayment);
                        }
                        else if (pwRecoveryDeferredTransaction.ModuleName.ToLower() == "cabify")
                        {
                            await ProccessToUpdateMSTransportAsync(newPwDeferredtransaction, pwRecoveryDeferredTransaction.MaasAppId, newPwDeferredtransaction.MaasAppId);
                        }
                    }
                }

            }
            // CASO 3 : MontoInicial > MontoFinal
            else if (pwRecoveryDeferredTransaction.DeferredAmount > pwRecoveryDeferredTransaction.DeferredAmountFinal)
            {
                if (pwRecoveryDeferredTransaction.Status.Contains(PaymentWorkflowStatus.ERROR_CANCELED.ToString()))
                {
                    pwRecoveryDeferredTransaction = await CancelDeferredTransactionAsync(pwRecoveryDeferredTransaction);
                    if (pwRecoveryDeferredTransaction != null)
                    {

                        if (pwRecoveryDeferredTransaction.ModuleName.ToLower() == "parking")
                        {
                            await ProccessToUpdateMSParkingOnlyCancelAsync(pwRecoveryDeferredTransaction.MaasAppId);
                        }
                        else if (pwRecoveryDeferredTransaction.ModuleName.ToLower() == "cabify")
                        {
                            await ProccessToUpdateMSTransportOnlyCancelAsync(pwRecoveryDeferredTransaction.MaasAppId);
                        }

                        await Task.Delay(TimeSpan.FromSeconds(this._environmentVariables.DelayAfterCanceled));
                        var newPwDeferredtransaction = await TryPaymentOperationAsync(pwRecoveryDeferredTransaction,
                                                                                      customerCards,
                                                                                      Convert.ToDecimal(pwRecoveryDeferredTransaction.DeferredAmountFinal),
                                                                                      "INSERT");
                        if (newPwDeferredtransaction != null)
                        {
                            await RestartCustomerBlock(newPwDeferredtransaction);
                            if (pwRecoveryDeferredTransaction.ModuleName.ToLower() == "parking")
                            {
                                await ProccessToUpdateMSParkingFromCancelAsync(newPwDeferredtransaction, pwRecoveryDeferredTransaction.MaasAppId);
                                var mtNotificationPayment = await RetrieveMTSendNotificationsPayment(pwRecoveryDeferredTransaction);
                                if (mtNotificationPayment == null)
                                    return null;
                                await MTSendNotificationsPaymentAsync(mtNotificationPayment);
                            }
                            else if (pwRecoveryDeferredTransaction.ModuleName.ToLower() == "cabify")
                            {
                                await ProccessToUpdateMSTransportAsync(newPwDeferredtransaction, pwRecoveryDeferredTransaction.MaasAppId, newPwDeferredtransaction.MaasAppId);
                            }
                        }
                        else if (newPwDeferredtransaction == null)
                        {
                            await InsertNewPWDeferredTransactionPendingRecoveryAsyn(pwRecoveryDeferredTransaction);
                        }
                    }
                }

            }

            return pwRecoveryDeferredTransaction;
        }

        private async Task<PWDeferredTransaction> TryConfirmDeferredTransactionAsync(PWDeferredTransaction item,
                                                                                     List<PWCustomerCardResponse> customerCards)
        {

            var cardToPay = GetCardUserToPaymentByCognito(customerCards, item.ModuleName, item.CognitoUserId);
            if (cardToPay == null || cardToPay.PwCustomerCardId == 0)
            {

                Console.WriteLine($"Fallo obtener tarjeta : {JsonConvert.SerializeObject(item)}");
                return null;
            }

            var order = await RetrieveExecuteOrderTcClient(item.PwResponseTransactionId);
            if (order == null)
            {
                Console.WriteLine($"TryConfirmDeferredTransactionAsync: El parametro OrderUuid no puede ser vacio: {JsonConvert.SerializeObject(item)}");
                return null;
            }


            var order_uuid = order.OrderUuid;
            var confirmRequest = GeneratorRequestConfirm(item, order_uuid);
            var confirmResponse = await this._pwConfirmDeferredOrderBusiness.ConfirmDeferredOrderBusinessAsync(confirmRequest);

            if (confirmResponse.httpCode == 200)
            {
                item.Status = PaymentWorkflowStatus.CONFIRMED_RECOVERY.ToString();
                item.StatusOK = true;
                item.Confirm = true;
                item.ConfirmationDate = DateTime.Now;
                item.DeferredAmountDebit = item.DeferredAmountFinal;
                if (item.DeferredAmount == item.DeferredAmountFinal)
                    item.DeferredAmountDifference = 0;
                else if (item.DeferredAmount > item.DeferredAmountFinal)
                    item.DeferredAmountDifference = item.DeferredAmount - item.DeferredAmountFinal;
                else if (item.DeferredAmount > item.DeferredAmountFinal)
                    item.DeferredAmountDifference = item.DeferredAmountFinal - item.DeferredAmount;

                return item;
            }

            return null;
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

        private static PWCustomerCardResponse GetCardUserToPaymentByCognito(List<PWCustomerCardResponse> data,
                                                                            string service,
                                                                            string cognitoUserId)
        {
            var cardsUser = data.Where(x => x.CognitoUserId == cognitoUserId).ToList();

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

        private bool IsValidForRecovery(PWDeferredTransaction recovery)
        {
            if (recovery.DeferredAmount <= 0)
                return false;

            if (!recovery.DeferredAmountFinal.HasValue || recovery.DeferredAmountFinal <= 0)
                return false;

            return true;
        }

        public async Task RestartCustomerBlock(PWDeferredTransaction pwDeferredTransaction)
        {
            var guidCognitoUserId = Guid.Parse(pwDeferredTransaction.CognitoUserId);
            Expression<Func<UserMaasApp, bool>> um = e => e.CognitoUserId == guidCognitoUserId;
            var userMaasAppClient = await this._aplicationRepository.GetLastFirstOrDefaultAsync(um);
            if (userMaasAppClient == null)
            {
                Console.WriteLine($"No se encontro usuario para desbloqueo en UserMaasApp: {pwDeferredTransaction.CognitoUserId}");
                return;
            }

            var paymentsPending = await GetDeferredTransactionPending(pwDeferredTransaction.CognitoUserId);
            if (paymentsPending.Count > 0)
            {
                Console.WriteLine($"El usuario tiene pagos pendientes: {pwDeferredTransaction.CognitoUserId}");
                return;
            }

            var item = new CustomerBlockRequestDto
            {
                userId = userMaasAppClient.PkUserId,
                allBlocked = false,
                parkingBlocked = false,
                cabifyBlocked = false,
                reason = "RECOVERY_SUCCESS",
                paymentMethod = pwDeferredTransaction.ModuleName
            };

            var response = await this._customerBlockBusiness.CustomerBlockAsync(item);
            Console.WriteLine($"Usuario Desbloqueado: {JsonConvert.SerializeObject(item)}");
        }

        private async Task<MTSendNotificationPaymentOnDemandRequestDto> RetrieveMTSendNotificationsPayment(PWDeferredTransaction item)
        {
            var sessionId = string.Empty;
            Expression<Func<MTParkingCreateSession, bool>> um = e => e.MaasAppId == item.MaasAppId;
            var createSession = await this._aplicationRepository.GetFirstOrDefaultAsync(um);
            if (createSession == null)
            {
                Expression<Func<MTParkingEndedSession, bool>> un = e => e.MaasAppId == item.MaasAppId;
                var endedSession = await this._aplicationRepository.GetFirstOrDefaultAsync(un);
                if (endedSession != null)
                    sessionId = endedSession.SessionId;
            }
            else
                sessionId = createSession.SessionId;


            if (string.IsNullOrEmpty(sessionId))
            {
                Console.WriteLine($"RetrieveMTSendNotificationsPayment Fallo obtener SessionId: {JsonConvert.SerializeObject(item)}");
                return null;
            }

            var mtInfo = new MTSendNotificationPaymentOnDemandRequestDto
            {
                cognitoUserId = item.CognitoUserId,
                transactionId = item.PwResponseTransactionId,
                maasAppId = item.MaasAppId,
                sessionId = sessionId
            };

            return mtInfo;
        }

        private async Task<MTSendNotificationPaymentOnDemandRequestDto> RetrieveMTSendNotificationsPaymentJerarquia(PWDeferredTransaction item)
        {
            var sessionId = string.Empty;
            Expression<Func<MTParkingCreateSession, bool>> um = e => e.MaasAppId == item.MaasAppIdParent;
            var createSession = await this._aplicationRepository.GetFirstOrDefaultAsync(um);
            if (createSession == null)
            {
                Expression<Func<MTParkingEndedSession, bool>> un = e => e.MaasAppId == item.MaasAppIdParent;
                var endedSession = await this._aplicationRepository.GetFirstOrDefaultAsync(un);
                if (endedSession != null)
                    sessionId = endedSession.SessionId;
            }
            else
                sessionId = createSession.SessionId;


            if (string.IsNullOrEmpty(sessionId))
            {
                Console.WriteLine($"RetrieveMTSendNotificationsPaymentJerarquia Fallo obtener SessionId: {JsonConvert.SerializeObject(item)}");
                return null;
            }

            var mtInfo = new MTSendNotificationPaymentOnDemandRequestDto
            {
                cognitoUserId = item.CognitoUserId,
                transactionId = item.PwResponseTransactionId,
                maasAppId = item.MaasAppIdParent,
                sessionId = sessionId
            };

            return mtInfo;
        }

        private async Task MTSendNotificationsPaymentAsync(MTSendNotificationPaymentOnDemandRequestDto model)
        {
            await this._sendNotificationPaymentBusiness.CreateOnDemandQuotePaymentAsync(model);
        }

        private async Task ProccessToUpdateMSTransportAsync(PWDeferredTransaction pwDeferredTransaction, string maasAppId, string newMaasAppId = "")
        {
            var journeyInformationPayment = await GetJourneyInformationPaymentAsync(maasAppId);
            if (journeyInformationPayment == null)
            {
                Console.WriteLine($"Fallo obtener informacion en MS transporte publico: {JsonConvert.SerializeObject(pwDeferredTransaction)}");
                return;
            }


            JourneyInformationPayment journeyInformationPaymentNew = null;

            if (pwDeferredTransaction.DeferredAmount == pwDeferredTransaction.DeferredAmountFinal)
            {
                journeyInformationPayment.Status = journeyInformationPayment.Status != PaymentWorkflowStatus.CANCELED.ToString() ?
                                                                                       pwDeferredTransaction.Status :
                                                                                       journeyInformationPayment.Status;

                if (!string.IsNullOrEmpty(newMaasAppId))
                {
                    journeyInformationPaymentNew = await GeneratorJourneyInformationPaymentAsync(DateTime.Now,
                                                                                                 Convert.ToDecimal(pwDeferredTransaction.DeferredAmountFinal),
                                                                                                  PaymentWorkflowStatus.CONFIRMED_RECOVERY.ToString(),
                                                                                                  pwDeferredTransaction.MaasAppId,
                                                                                                  journeyInformationPayment.JourneyInformationUserId,
                                                                                                  pwDeferredTransaction.PwCustomerCardId);
                }

            }
            else if (pwDeferredTransaction.DeferredAmount < pwDeferredTransaction.DeferredAmountFinal)
            {
                journeyInformationPayment.Status = pwDeferredTransaction.Status;
                if (!string.IsNullOrEmpty(newMaasAppId))
                {
                    journeyInformationPaymentNew = await GeneratorJourneyInformationPaymentAsync(DateTime.Now,
                                                                                                  Convert.ToDecimal(pwDeferredTransaction.DeferredAmountFinal) - Convert.ToDecimal(pwDeferredTransaction.DeferredAmount),
                                                                                                  PaymentWorkflowStatus.CONFIRMED_RECOVERY.ToString(),
                                                                                                  newMaasAppId,
                                                                                                  journeyInformationPayment.JourneyInformationUserId,
                                                                                                  pwDeferredTransaction.PwCustomerCardId);
                }

            }
            else if (pwDeferredTransaction.DeferredAmount > pwDeferredTransaction.DeferredAmountFinal)
            {
                journeyInformationPayment.Status = PaymentWorkflowStatus.CANCELED.ToString();
                if (!string.IsNullOrEmpty(newMaasAppId))
                {
                    journeyInformationPaymentNew = await GeneratorJourneyInformationPaymentAsync(DateTime.Now,
                                                                                                 Convert.ToDecimal(pwDeferredTransaction.DeferredAmountFinal),
                                                                                                 PaymentWorkflowStatus.CONFIRMED_RECOVERY.ToString(),
                                                                                                 pwDeferredTransaction.MaasAppId,
                                                                                                 journeyInformationPayment.JourneyInformationUserId,
                                                                                                 pwDeferredTransaction.PwCustomerCardId);
                }
            }

            await this._aplicationRepository.UpdateEntityNotTrackingAsync(journeyInformationPayment);
            if (journeyInformationPaymentNew != null)
                await this._aplicationRepository.InsertAsync(journeyInformationPaymentNew);
        }

        private async Task ProccessToUpdateMSTransportOnlyCancelAsync(string maasAppId)
        {
            var journeyInformationPayment = await GetJourneyInformationPaymentAsync(maasAppId);
            if (journeyInformationPayment == null)
            {
                Console.WriteLine($"ProccessToUpdateMSTransportOnlyCancelAsync Fallo obtener informacion en MS transporte publico: {JsonConvert.SerializeObject(maasAppId)}");
                return;
            }

            journeyInformationPayment.Status = PaymentWorkflowStatus.CANCELED.ToString();
            await this._aplicationRepository.UpdateEntityNotTrackingAsync(journeyInformationPayment);
        }

        private async Task<JourneyInformationPayment> GetJourneyInformationPaymentAsync(string maasAppId)
        {
            Expression<Func<JourneyInformationPayment, bool>> id = journeyInformationPayment => journeyInformationPayment.MaasAppId == maasAppId;
            return await _aplicationRepository.GetFirstOrDefaultAsync(id);
        }

        public async Task<JourneyInformationPayment> GeneratorJourneyInformationPaymentAsync(DateTime createDate,
                                                                                              decimal amountCollected,
                                                                                              string status,
                                                                                              string maasAppId,
                                                                                              long journeyInformationUserId,
                                                                                              int pwCustomerCardId,
                                                                                              long journeyInformationPaymentId = 0)
        {

            var cardInformation = await GetPwCustomerCard(pwCustomerCardId);
            var typecard = cardInformation != null ? cardInformation.CardType : string.Empty;
            return new JourneyInformationPayment
            {
                JourneyInformationPaymentId = journeyInformationPaymentId,
                CreateDate = createDate,
                AmountCollected = amountCollected,
                Status = status,
                MaasAppId = maasAppId,
                JourneyInformationUserId = journeyInformationUserId,
                CardType = string.IsNullOrEmpty(typecard) ? "UNTYPE" : (typecard.Equals(PaymentWorkflowStatus.CREDITO.ToString(), StringComparison.OrdinalIgnoreCase) ? "CREDIT" : typecard),
                CardLastFourNumber = cardInformation != null ? this._appCryptographySecurityBusiness.Decrypted(cardInformation.CardLastFourNumber) : "0000",
                CardBrand = cardInformation != null ? cardInformation.PwResponseBrand : "UNBRAND",
            };
        }

        private async Task ProccessToUpdateMSParkingAsync(PWDeferredTransaction item, string maasAppId, string newMaasAppId = "")
        {
            var mtParkingDeferredPayment = await GetParkingDeferredPaymentsAsync(maasAppId);
            var mtParkingCreateSession = await GetParkingCreateSessionsAsync(maasAppId);
            var mtParkingEndedSession = await GetParkingEndedSessionsAsync(maasAppId);

            if (mtParkingCreateSession == null && mtParkingEndedSession == null)
            {
                Console.WriteLine($"ProccessToUpdateMSParkingAsync No se encontro la session: {JsonConvert.SerializeObject(item)}");
                return;
            }
            else if (mtParkingDeferredPayment == null)
            {
                Console.WriteLine($"ProccessToUpdateMSParkingAsync No se encontro el pago de la session: {JsonConvert.SerializeObject(item)}");
                return;
            }

            string sessionId = mtParkingCreateSession?.SessionId ?? mtParkingEndedSession?.SessionId ?? null;
            string ally = mtParkingCreateSession?.Ally ?? mtParkingEndedSession?.Ally ?? null;
            var amountFinal = mtParkingEndedSession.AmountDue - mtParkingEndedSession.AmountPaid;

            //Comparacion de montos
            if (item.DeferredAmountFinal == amountFinal || item.DeferredAmountFinal < amountFinal)
            {

                mtParkingEndedSession.PaymentStatus = PaymentWorkflowStatus.PAID_TASK_NUM_DAYS.ToString();

                await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingEndedSession);

                mtParkingDeferredPayment.PaymentStatus = PaymentWorkflowStatus.CONFIRMED.ToString();
                if (string.IsNullOrEmpty(item.MaasAppIdParent))
                {
                    mtParkingDeferredPayment.AmountDeferred = amountFinal;
                }
                await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingDeferredPayment);

                if (mtParkingCreateSession.Amount < amountFinal && !string.IsNullOrEmpty(newMaasAppId))
                {
                    var amount = amountFinal - mtParkingCreateSession.Amount;
                    var mtParkingDeferredPaymentNew = GeneratorMTParkingDeferredPayment(sessionId,
                                                                                        Convert.ToDecimal(amount),
                                                                                        Convert.ToDecimal(amount),
                                                                                        newMaasAppId,
                                                                                        PaymentWorkflowStatus.CONFIRMED_RECOVERY.ToString(),
                                                                                        item.Order_Uuid,
                                                                                        item.PwResponseTransactionId,
                                                                                        DateTime.Now,
                                                                                        item.CognitoUserId,
                                                                                        item.PwCustomerCardId,
                                                                                        ally);


                    await this._aplicationRepository.InsertAsync(mtParkingDeferredPaymentNew);
                }
            }
            else if (mtParkingCreateSession.Amount > amountFinal)
            {
                mtParkingCreateSession.MaasAppId = newMaasAppId;
                await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingCreateSession);

                mtParkingEndedSession.PaymentStatus = PaymentWorkflowStatus.PAID_TASK_NUM_DAYS.ToString();
                mtParkingEndedSession.MaasAppId = newMaasAppId;
                await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingEndedSession);

                mtParkingDeferredPayment.PaymentStatus = PaymentWorkflowStatus.CANCELED.ToString();
                await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingDeferredPayment);

                if (!string.IsNullOrEmpty(newMaasAppId))
                {
                    var mtParkingDeferredPaymentNew = GeneratorMTParkingDeferredPayment(sessionId,
                                                                                        Convert.ToDecimal(amountFinal),
                                                                                        Convert.ToDecimal(amountFinal),
                                                                                        newMaasAppId,
                                                                                        PaymentWorkflowStatus.CONFIRMED_RECOVERY.ToString(),
                                                                                        item.Order_Uuid,
                                                                                        item.PwResponseTransactionId,
                                                                                        DateTime.Now,
                                                                                        item.CognitoUserId,
                                                                                        item.PwCustomerCardId,
                                                                                        ally);


                    await this._aplicationRepository.InsertAsync(mtParkingDeferredPaymentNew);
                }

            }

        }

        private async Task Proccess_ToUpdateMSParkingAsync(PWDeferredTransaction item)
        {
            var mtParkingDeferredPayment = await GetParkingDeferredPaymentsAsync(item.MaasAppIdParent);
            var mtParkingCreateSession = await GetParkingCreateSessionsAsync(item.MaasAppIdParent);
            var mtParkingEndedSession = await GetParkingEndedSessionsAsync(item.MaasAppIdParent);
            var pwDeferredTransaction = await GetDeferredTransactionAsync(item.MaasAppIdParent);

            if (mtParkingCreateSession == null && mtParkingEndedSession == null)
            {
                Console.WriteLine($"Proccess_ToUpdateMSParking2Async No se encontro la session: {JsonConvert.SerializeObject(item)}");
                return;
            }
            else if (mtParkingDeferredPayment == null)
            {
                Console.WriteLine($"Proccess_ToUpdateMSParking2Async No se encontro el pago de la session: {JsonConvert.SerializeObject(item)}");
                return;
            }
            else if (pwDeferredTransaction == null)
            {
                Console.WriteLine($"Proccess_ToUpdateMSParkingAsync No se encontro el pago de la session: {JsonConvert.SerializeObject(item)}");
                return;
            }


            string sessionId = mtParkingCreateSession?.SessionId ?? mtParkingEndedSession?.SessionId ?? null;
            string ally = mtParkingCreateSession?.Ally ?? mtParkingEndedSession?.Ally ?? null;
            var amountFinal = mtParkingEndedSession.AmountDue - mtParkingEndedSession.AmountPaid;


            if (pwDeferredTransaction.Status.Contains(PaymentWorkflowStatus.CONFIRMED.ToString()))
            {
                mtParkingEndedSession.PaymentStatus = PaymentWorkflowStatus.PAID_TASK_NUM_DAYS.ToString();
                await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingEndedSession);

                mtParkingDeferredPayment.PaymentStatus = PaymentWorkflowStatus.CONFIRMED.ToString();
                await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingDeferredPayment);

            }
            else if (pwDeferredTransaction.Status.Contains(PaymentWorkflowStatus.CANCELED.ToString()))
            {
                mtParkingCreateSession.MaasAppId = item.MaasAppId;
                await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingCreateSession);

                mtParkingEndedSession.MaasAppId = item.MaasAppId;
                mtParkingEndedSession.PaymentStatus = PaymentWorkflowStatus.PAID_TASK_NUM_DAYS.ToString();
                await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingEndedSession);

                mtParkingDeferredPayment.PaymentStatus = PaymentWorkflowStatus.CANCELED_TASK.ToString();
                await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingDeferredPayment);

            }

            var mtParkingDeferredPaymentNew = GeneratorMTParkingDeferredPayment(sessionId,
                                                                                Convert.ToDecimal(item.DeferredAmountFinal),
                                                                                Convert.ToDecimal(item.DeferredAmountFinal),
                                                                                item.MaasAppId,
                                                                                PaymentWorkflowStatus.CONFIRMED_RECOVERY.ToString(),
                                                                                item.Order_Uuid,
                                                                                item.PwResponseTransactionId,
                                                                                DateTime.Now,
                                                                                item.CognitoUserId,
                                                                                item.PwCustomerCardId,
                                                                                ally);


            mtParkingDeferredPaymentNew.OrderUuid = (await GetPWExecuteOrderTcClientAsync(item.PwResponseTransactionId)).OrderUuid;
            await this._aplicationRepository.InsertAsync(mtParkingDeferredPaymentNew);


        }

        private async Task ProccessToUpdateMSParkingJerarquiaAsync(PWDeferredTransaction item, string maasAppIdBase, string newMaasAppId)
        {
            var mtParkingDeferredPayment = await GetParkingDeferredPaymentsAsync(maasAppIdBase);
            var mtParkingCreateSession = await GetParkingCreateSessionsAsync(maasAppIdBase);
            var mtParkingEndedSession = await GetParkingEndedSessionsAsync(maasAppIdBase);

            if (mtParkingCreateSession == null && mtParkingEndedSession == null)
            {
                Console.WriteLine($"ProccessToUpdateMSParkingJerarquiaAsync No se encontro la session: {JsonConvert.SerializeObject(item)}");
                return;
            }
            else if (mtParkingDeferredPayment == null)
            {
                Console.WriteLine($"ProccessToUpdateMSParkingJerarquiaAsync No se encontro el pago de la session: {JsonConvert.SerializeObject(item)}");
                return;
            }

            var deferredTransactions = await GetDeferredTransactionAsync(maasAppIdBase, newMaasAppId);
            if (deferredTransactions.Count == 1)
            {
                mtParkingCreateSession.MaasAppId = newMaasAppId;
                mtParkingEndedSession.MaasAppId = newMaasAppId;
            }
            else if (deferredTransactions.Count > 1)
            {
                var maasAppId = deferredTransactions.MaxBy(t => t.DeferredAmountFinal).MaasAppId;
                mtParkingCreateSession.MaasAppId = maasAppId;
                mtParkingEndedSession.MaasAppId = maasAppId;
            }
            await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingCreateSession);

            mtParkingEndedSession.PaymentStatus = PaymentWorkflowStatus.PAID_TASK_NUM_DAYS.ToString();
            await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingEndedSession);

            mtParkingDeferredPayment.PaymentStatus = PaymentWorkflowStatus.CONFIRMED_RECOVERY.ToString();
            mtParkingDeferredPayment.AmountDeferred = mtParkingDeferredPayment.Amount;
            await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingDeferredPayment);

            var mtParkingDeferredPaymentNew = GeneratorMTParkingDeferredPayment(mtParkingEndedSession.SessionId,
                                                                                item.DeferredAmount,
                                                                                Convert.ToDecimal(item.DeferredAmountFinal),
                                                                                newMaasAppId,
                                                                                PaymentWorkflowStatus.CONFIRMED_RECOVERY.ToString(),
                                                                                item.Order_Uuid,
                                                                                item.PwResponseTransactionId,
                                                                                DateTime.Now,
                                                                                item.CognitoUserId,
                                                                                item.PwCustomerCardId,
                                                                                mtParkingEndedSession.Ally);
            await this._aplicationRepository.InsertAsync(mtParkingDeferredPaymentNew);
        }

        private async Task ProccessToUpdateMSParkingOnlyCancelAsync(string maasAppId)
        {
            var mtParkingDeferredPayment = await GetParkingDeferredPaymentsAsync(maasAppId);

            if (mtParkingDeferredPayment == null)
            {
                Console.WriteLine($"ProccessToUpdateMSParkingOnlyCancelAsync No se encontro el pago de la session: {maasAppId}");
                return;
            }

            mtParkingDeferredPayment.PaymentStatus = PaymentWorkflowStatus.CANCELED.ToString();
            await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingDeferredPayment);
        }

        private async Task ProccessToUpdateMSParkingFromCancelAsync(PWDeferredTransaction item, string maasAppIdBase)
        {
            var mtParkingDeferredPayment = await GetParkingDeferredPaymentsAsync(maasAppIdBase);
            var mtParkingCreateSession = await GetParkingCreateSessionsAsync(maasAppIdBase);
            var mtParkingEndedSession = await GetParkingEndedSessionsAsync(maasAppIdBase);

            if (mtParkingCreateSession == null && mtParkingEndedSession == null)
            {
                Console.WriteLine($"ProccessToUpdateMSParkingFromCancelAsync No se encontro la session: {JsonConvert.SerializeObject(item)}");
                return;
            }
            else if (mtParkingDeferredPayment == null)
            {
                Console.WriteLine($"ProccessToUpdateMSParkingFromCancelAsync No se encontro el pago de la session: {JsonConvert.SerializeObject(item)}");
                return;
            }

            mtParkingCreateSession.MaasAppId = item.MaasAppId;
            await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingCreateSession);

            mtParkingEndedSession.MaasAppId = item.MaasAppId;
            mtParkingEndedSession.PaymentStatus = PaymentWorkflowStatus.PAID_TASK_NUM_DAYS.ToString();
            await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingEndedSession);

            mtParkingDeferredPayment.PaymentStatus = PaymentWorkflowStatus.CANCELED.ToString();
            await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtParkingDeferredPayment);

            var mtParkingDeferredPaymentNew = GeneratorMTParkingDeferredPayment(mtParkingDeferredPayment.SessionId,
                                                                                item.DeferredAmount,
                                                                                Convert.ToDecimal(item.DeferredAmountFinal),
                                                                                item.MaasAppId,
                                                                                PaymentWorkflowStatus.CONFIRMED_RECOVERY.ToString(),
                                                                                item.Order_Uuid,
                                                                                item.PwResponseTransactionId,
                                                                                DateTime.Now,
                                                                                item.CognitoUserId,
                                                                                item.PwCustomerCardId,
                                                                                mtParkingDeferredPayment.Ally);

            await this._aplicationRepository.InsertAsync(mtParkingDeferredPaymentNew);
        }

        private MTParkingDeferredPayment GeneratorMTParkingDeferredPayment(string sessionId,
                                                                           decimal amount,
                                                                           decimal amountDeferred,
                                                                           string maasAppId,
                                                                           string paymentStatus,
                                                                           string orderUuid,
                                                                           string transactionId,
                                                                           DateTime createDate,
                                                                           string cognitoUserId,
                                                                           int pwCustomerCardId,
                                                                           string ally)
        {
            return new MTParkingDeferredPayment
            {
                SessionId = sessionId,
                Amount = amount,
                AmountDeferred = amountDeferred,
                MaasAppId = maasAppId,
                PaymentStatus = paymentStatus,
                OrderUuid = orderUuid,
                TransactionId = transactionId,
                CreateDate = createDate,
                CognitoUserId = cognitoUserId,
                PwCustomerCardId = pwCustomerCardId,
                Ally = ally
            };
        }


        private async Task<MTParkingDeferredPayment> GetParkingDeferredPaymentsAsync(string maasAppId)
        {
            Expression<Func<MTParkingDeferredPayment, bool>> filter = mtDeferred => mtDeferred.MaasAppId == maasAppId;
            return await _aplicationRepository.GetFirstOrDefaultAsync(filter);
        }

        private async Task<List<PWDeferredTransaction>> GetDeferredTransactionAsync(string maasAppIdBase, string newMaasAppId)
        {
            Expression<Func<PWDeferredTransaction, bool>> filter = mtDeferred => (mtDeferred.MaasAppId == maasAppIdBase || mtDeferred.MaasAppIdParent == newMaasAppId ||
                                                                                 mtDeferred.MaasAppId == newMaasAppId || mtDeferred.MaasAppIdParent == maasAppIdBase) &&
                                                                                 mtDeferred.Status.Contains(PaymentWorkflowStatus.CONFIRMED.ToString());
            return await _aplicationRepository.GetToListAsync(filter);
        }


        private async Task<PWDeferredTransaction> GetDeferredTransactionAsync(string maasAppIdBase)
        {
            Expression<Func<PWDeferredTransaction, bool>> filter = mtDeferred => mtDeferred.MaasAppId == maasAppIdBase;
            return await _aplicationRepository.GetFirstOrDefaultAsync(filter);
        }

        private async Task<MTParkingEndedSession> GetParkingEndedSessionsAsync(string maasAppId)
        {
            Expression<Func<MTParkingEndedSession, bool>> query = mtEndedSession => mtEndedSession.MaasAppId == maasAppId;
            return await _aplicationRepository.GetFirstOrDefaultAsync(query);
        }

        private async Task<MTParkingCreateSession> GetParkingCreateSessionsAsync(string maasAppId)
        {
            Expression<Func<MTParkingCreateSession, bool>> query = mtEndedSession => mtEndedSession.MaasAppId == maasAppId;
            return await _aplicationRepository.GetFirstOrDefaultAsync(query);
        }

        private async Task<PWExecuteOrderTcClient> GetPWExecuteOrderTcClientAsync(string transactionId)
        {
            Expression<Func<PWExecuteOrderTcClient, bool>> query = order => order.PwResponseTransactionId == transactionId;
            return await _aplicationRepository.GetFirstOrDefaultAsync(query);
        }

        private async Task<PWDeferredTransaction> TryPaymentOperationAsync(PWDeferredTransaction item,
                                                                           List<PWCustomerCardResponse> customerCards,
                                                                           decimal amountDebit,
                                                                           string type)
        {
            var cardToPay = GetCardUserToPaymentByCognito(customerCards, item.ModuleName, item.CognitoUserId);
            if (cardToPay == null || cardToPay.PwCustomerCardId == 0)
                return null;

            var paymentRequest = GeneratorOperationPaymentRequest(item, cardToPay.PwCustomerCardId, amountDebit);
            var paymentResponse = await this._pwPaymentBusiness.PaymentBusinessAsync(paymentRequest);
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
                    else if (item.DeferredAmount > item.DeferredAmountFinal)
                        item.DeferredAmountDifference = item.DeferredAmountFinal - item.DeferredAmount;

                    await this._aplicationRepository.UpdateEntityNotTrackingAsync(item);

                    return item;
                }
                else if (type == "INSERT")
                {
                    var newDeferredTransation = GeneratorPWDeferredTransaction(item.CognitoUserId,
                                                                               paymentResponse.Data.MaasAppId,
                                                                               item.MaasAppId,
                                                                               paymentRequest.amount,
                                                                               paymentRequest.amount,
                                                                               0M,
                                                                               paymentRequest.amount,
                                                                               PaymentWorkflowStatus.CONFIRMED_RECOVERY.ToString(),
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

                    var newDeferredTransation = GeneratorPWDeferredTransaction(item.CognitoUserId,
                                                                               paymentResponse.Data.MaasAppId,
                                                                               //item.MaasAppId,
                                                                               item.MaasAppIdParent,
                                                                               paymentRequest.amount,
                                                                               paymentRequest.amount,
                                                                               0M,
                                                                               paymentRequest.amount,
                                                                               PaymentWorkflowStatus.CONFIRMED_RECOVERY.ToString(),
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

                    var newDeferredTransation = GeneratorPWDeferredTransaction(item.CognitoUserId,
                                                                               paymentResponse.Data.MaasAppId,
                                                                               item.MaasAppId,
                                                                               paymentRequest.amount,
                                                                               paymentRequest.amount,
                                                                               0M,
                                                                               paymentRequest.amount,
                                                                               PaymentWorkflowStatus.CONFIRMED_RECOVERY.ToString(),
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

            return null;
        }


        public PaymentOperationRequestDto GeneratorOperationPaymentRequest(PWDeferredTransaction item,
                                                                           int pwCustomerCardId,
                                                                           decimal amountDebit)
        {
            return GeneratorOperationPaymentRequest(item.CognitoUserId,
                                                    pwCustomerCardId,
                                                    amountDebit,
                                                    "",//maasAppId vacio para que se genere uno nuevo,
                                                    PaymentWorkflowStatus.CANCELED.ToString(),
                                                    item.ModuleName);
        }

        private static PaymentOperationRequestDto GeneratorOperationPaymentRequest(string cognitoUserId,
                                                                                   int pwCustomerCardId,
                                                                                   decimal amountDebit,
                                                                                   string maasAppId,
                                                                                   string additionalData,
                                                                                   string moduleName)
        {
            return new PaymentOperationRequestDto
            {
                cognitoUserId = cognitoUserId,
                pwCustomerCardId = pwCustomerCardId,
                amount = amountDebit,
                maasAppId = maasAppId,
                ip = Utilities.RandomColombiaBogotaIPv4(),
                additionalData = additionalData,
                moduleName = moduleName
            };
        }

        public PWDeferredTransaction GeneratorPWDeferredTransaction(string cognitoUserId,
                                                             string maasAppId,
                                                             string maasAppIdParent,
                                                             decimal deferredAmount,
                                                             decimal deferredAmountFinal,
                                                             decimal deferredAmountDebit,
                                                             decimal deferredAmountDiference,
                                                             string status,
                                                             bool statusok,
                                                             bool confirm,
                                                             bool cancel,
                                                             DateTime createDate,
                                                             DateTime confirmationDate,
                                                             int pwCustomerCardId,
                                                             string moduleName,
                                                             string pwResponseTransactionId,
                                                             string parentPwTransactionId,
                                                             bool directCancel,
                                                             string order_uuid)
        {
            var pwDeferredTransaction = new PWDeferredTransaction
            {
                CognitoUserId = cognitoUserId,
                MaasAppId = maasAppId,
                MaasAppIdParent = maasAppIdParent,
                DeferredAmount = deferredAmount,
                DeferredAmountFinal = deferredAmountFinal,
                DeferredAmountDifference = deferredAmountDiference,
                DeferredAmountDebit = deferredAmountDebit == 0M ? deferredAmountFinal : deferredAmountDebit,
                Status = status,
                StatusOK = statusok,
                Confirm = confirm,
                Cancel = cancel,
                CreateDate = DateTime.Now,
                ConfirmationDate = confirmationDate,
                PwCustomerCardId = pwCustomerCardId,
                ModuleName = moduleName,
                PwResponseTransactionId = pwResponseTransactionId,
                ParentPwTransactionId = parentPwTransactionId,
                DirectCancel = directCancel,
                Order_Uuid = order_uuid
            };

            return pwDeferredTransaction;
        }


        public async Task<PWDeferredTransaction> CancelDeferredTransactionAsync(PWDeferredTransaction item)
        {
            var request = await GeneratorRequestCancelRetry(item);
            if (request == null)
            {
                Console.WriteLine($"CancelDeferredTransactionAsync: El parametro OrderUuid no puede ser vacio: {JsonConvert.SerializeObject(item)}");
                return null;
            }

            var response = await this._pwCancelDeferredOrderBusiness.CancelDeferredOrderBusinessAsync(request);

            if (response.httpCode == 200)
            {
                item.Status = PaymentWorkflowStatus.CANCELED.ToString();
                item.StatusOK = true;
                item.Cancel = true;
                item.ConfirmationDate = DateTime.Now;
                return item;
            }

            return null;
        }

        private async Task<PWCustomerCard> GetPwCustomerCard(int pwCustomerCardId)
        {
            Expression<Func<PWCustomerCard, bool>> query = card => card.PwCustomerCardId == pwCustomerCardId;
            return await _aplicationRepository.GetFirstOrDefaultAsync(query);
        }


        public async Task<PWDeferredTransaction> InsertNewPWDeferredTransactionPendingRecoveryAsyn(PWDeferredTransaction item)
        {
            var newDeferredTransation = GeneratorPWDeferredTransaction(item.CognitoUserId,
                                                                       Utilities.MaasAppIdGenerate(8),
                                                                       item.MaasAppId,
                                                                       Convert.ToDecimal(item.DeferredAmountFinal),
                                                                       Convert.ToDecimal(item.DeferredAmountFinal),
                                                                       0M,
                                                                       0M,
                                                                       PaymentWorkflowStatus.ERROR_RECOVERY.ToString(),
                                                                       false,
                                                                       false,
                                                                       false,
                                                                       item.CreateDate,
                                                                       Convert.ToDateTime("01/01/1900"),
                                                                       0,
                                                                       item.ModuleName,
                                                                       null,
                                                                       null,
                                                                       false,
                                                                       null);

            await this._aplicationRepository.InsertAsync(newDeferredTransation);
            return newDeferredTransation;
        }

        #endregion


        #region METODOS_COMUNES

        public async Task<List<ModulePaymentMethodCard>> RetrieveModulePaymentMethodCardCredit()
        {
            Expression<Func<ModulePaymentMethodCard, bool>> queryModulePaymentMethodCard = modulePMC => modulePMC.Enabled && modulePMC.OnlyCredit;
            return await _aplicationRepository.GetToListAsync(queryModulePaymentMethodCard);
        }

        public async Task<PWDeferredTransaction> UpdatePWDeferredTransaction(string maasAppId, string status)
        {
            Expression<Func<PWDeferredTransaction, bool>> query = let => let.MaasAppId == maasAppId;
            var deferredTransaction = await _aplicationRepository.GetFirstOrDefaultAsync(query);
            if (deferredTransaction != null)
            {
                deferredTransaction.Status = status;
                deferredTransaction.StatusOK = true;
                if (status == PaymentWorkflowStatus.CONFIRMED_RECOVERY.ToString())
                    deferredTransaction.Confirm = true;
                else if (status.Contains(PaymentWorkflowStatus.CANCELED.ToString(), StringComparison.OrdinalIgnoreCase))
                    deferredTransaction.Cancel = true;

                deferredTransaction.ConfirmationDate = DateTime.Now;

                await this._aplicationRepository.UpdateEntityNotTrackingAsync(deferredTransaction);
            }

            return deferredTransaction;
        }

        private async Task<List<PWDeferredTransaction>> GetDeferredTransactionPending(string cognitoUserId)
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

            return lstDeferredTransactionPending;
        }

        #endregion

    }
}

