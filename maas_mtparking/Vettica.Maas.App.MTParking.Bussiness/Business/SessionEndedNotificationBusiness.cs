using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Security.Claims;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Bussiness.MapperProfile;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Models;
using Vettica.Maas.App.MTParking.Dtos.Request;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;
using static System.Collections.Specialized.BitVector32;
using static Vettica.Maas.App.MTParking.Common.Application.EnumCommon;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class SessionEndedNotificationBusiness : ISessionEndedNotificationBusiness
    {
        private readonly IMapper _mapper;
        private readonly IMapperExplicit _mapperExplicit;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IRetrieveNameAllyApiKey _retrieveNameAllyApiKey;
        private readonly IOptions<MTBusinessVariablesSettings> _mtBusinessVariablesSettings;
        private readonly IExecuteDeferredPaymentBusiness _executeDeferredPaymentBusiness;
        private readonly BackGroundWorkerBusiness _bgwSendNotificationPaymentBusiness;
        private readonly ISessionNotificationsRequestBusiness _sessionNotificationsRequestBusiness;
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);



        public SessionEndedNotificationBusiness(IMapper mapper,
                                                IMapperExplicit mapperExplicit,
                                                IHttpContextAccessor httpContextAccessor,
                                                IAplicationRepository aplicationRepository,
                                                IRetrieveNameAllyApiKey retrieveNameAllyApiKey,
                                                IOptions<MTBusinessVariablesSettings> mtBusinessVariablesSettings,
                                                IExecuteDeferredPaymentBusiness executeDeferredPaymentBusiness,
                                                ISessionNotificationsRequestBusiness sessionNotificationsRequestBusiness,
                                                BackGroundWorkerBusiness bgwSendNotificationPaymentBusiness)
        {
            this._mapper = mapper;
            this._mapperExplicit = mapperExplicit;
            this._httpContextAccessor = httpContextAccessor;
            this._aplicationRepository = aplicationRepository;
            this._retrieveNameAllyApiKey = retrieveNameAllyApiKey;
            this._mtBusinessVariablesSettings = mtBusinessVariablesSettings;
            this._executeDeferredPaymentBusiness = executeDeferredPaymentBusiness;
            this._sessionNotificationsRequestBusiness = sessionNotificationsRequestBusiness;
            this._bgwSendNotificationPaymentBusiness = bgwSendNotificationPaymentBusiness;
        }

        public async Task<CommonPropertyResponseDto> SessionEndedNotificationBusinessAsync(SessionEndedNotificationRequestDto model)
        {
            await _semaphore.WaitAsync();

            try
            {
                var api_key = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var ally = this._retrieveNameAllyApiKey.GetApiKeyNameAlly(api_key);

                var (validateSessionEnded, session, customer, sessionDeferredPayment) = await ValidateSessionEnded(model, ally);
                if (validateSessionEnded.httpCode != 200)
                    return validateSessionEnded;

                var amountDeferred = GetAmountDueDeferred(model.amountPaid, model.amountDue);
                var confirm_cancel = amountDeferred > 0 && model.paymentStatus.ToLower() == SessionWorkFlow.PENDING.ToString().ToLower();

                var amountTotal = 0M;
                var amountSurcharge = 0;
                if (confirm_cancel)
                {
                    amountSurcharge = CommissionAmount(amountDeferred);
                    amountTotal = amountDeferred + amountSurcharge;
                }
                model.amountDue = amountTotal;


                var executeDeferredPaymentRequest = SetExecuteDeferred(customer.CognitoUserId,
                                                                       sessionDeferredPayment.OrderUuid,
                                                                       sessionDeferredPayment.TransactionId,
                                                                       amountTotal,
                                                                       confirm_cancel);

                var executeDeferredPaymentResponse = await this._executeDeferredPaymentBusiness.ExecuteDeferredPaymentBusinessAsync(executeDeferredPaymentRequest);

                var maasAppId = string.Empty;
                var paymentStatus = string.Empty;
                var montoSuccessDebit = 0M;
                if (executeDeferredPaymentResponse.httpCode == 200 && confirm_cancel)
                {
                    if (executeDeferredPaymentResponse?.data?.transactions != null && executeDeferredPaymentResponse.data?.transactions?.Any() == true)
                    {
                        maasAppId = MaasAppIdToUpdate(executeDeferredPaymentResponse.data.transactions);
                        maasAppId = !string.IsNullOrEmpty(maasAppId) ? maasAppId : session.MaasAppId;
                        montoSuccessDebit = executeDeferredPaymentResponse.data.transactions.Where(x => x.transactionStatus == SessionWorkFlow.SUCCESS.ToString()).Sum(x => x.amount);
                        paymentStatus = montoSuccessDebit  >= (model.amountDue - model.amountPaid) ? SessionWorkFlow.PAID_AUTOMATIC_ACCESS.ToString() : SessionWorkFlow.PENDING.ToString();
                    }
                }
                else if (executeDeferredPaymentResponse.httpCode >= 400 && executeDeferredPaymentResponse.httpCode <= 499 && confirm_cancel)
                {
                    if (executeDeferredPaymentResponse?.data?.transactions != null && executeDeferredPaymentResponse.data?.transactions?.Any() == true)
                    {
                        maasAppId = MaasAppIdToUpdate(executeDeferredPaymentResponse.data.transactions);
                        maasAppId = !string.IsNullOrEmpty(maasAppId) ? maasAppId : session.MaasAppId;
                        montoSuccessDebit = executeDeferredPaymentResponse.data.transactions.Where(x => x.transactionStatus == SessionWorkFlow.SUCCESS.ToString()).Sum(x => x.amount); ;
                        paymentStatus = montoSuccessDebit >= (model.amountDue - model.amountPaid) ? SessionWorkFlow.PAID_AUTOMATIC_ACCESS.ToString() : SessionWorkFlow.PENDING.ToString(); 
                    }
                    else
                    {
                        maasAppId = !string.IsNullOrEmpty(maasAppId) ? maasAppId : session.MaasAppId;
                        paymentStatus = SessionWorkFlow.PENDING.ToString();
                    }
                }
                else
                {
                    maasAppId = !string.IsNullOrEmpty(maasAppId) ? maasAppId : session.MaasAppId;
                    paymentStatus = model.paymentStatus;
                }

                await InsertSessionEnded(model, ally, maasAppId, paymentStatus);
                var createSession = await UpdateCreateSession(session, maasAppId);

                if (executeDeferredPaymentResponse == null)
                    await UpdateDeferredPayment(sessionDeferredPayment);
                else if (executeDeferredPaymentResponse.data == null)
                    await UpdateDeferredPayment(sessionDeferredPayment);
                else if (executeDeferredPaymentResponse.data?.transactions?.Any() == true)
                    await UpdateDeferredPayment(executeDeferredPaymentResponse.data.transactions,
                                                executeDeferredPaymentResponse.data.deferredTransaction.deferredTransactions, 
                                                sessionDeferredPayment);
                else
                    await UpdateDeferredPayment(sessionDeferredPayment);

                var isSuccess = executeDeferredPaymentResponse?.httpCode == 200;
                if (confirm_cancel && isSuccess)
                {
                    var transactionId = TransactionIdToUpdate(executeDeferredPaymentResponse!.data.transactions);
                    SendNotificationPaymentAlly(ally, model, customer, amountDeferred, amountSurcharge, maasAppId, transactionId);
                }

                return await SetCommonPropertyResponse(200, true);
            }   
            finally
            {
                _semaphore.Release();
            }
        }

        #region METODOS_PRIVADOS

        private async Task<(CommonPropertyResponseDto response,
                            MTParkingCreateSession session,
                            MTParkingCustomer customer,
                            MTParkingDeferredPayment sessionDeferredPayment)>
                                                             ValidateSessionEnded(SessionEndedNotificationRequestDto model,
                                                                                  string ally)
        {
            if (!ValidatePaymentStatus(model.paymentStatus))
                return (await SetCommonPropertyResponse(400, false, "The payment status is not valid"), null, null, null);

            var session = await MTParkingCreateSession(model, ally);
            if (session == null)
                return (await SetCommonPropertyResponse(404, false, "Session Not Found"), null, null, null);
            else if (session.EndedSession)
                return (await SetCommonPropertyResponse(422, false, "The session has already been notified"), null, null, null);

            var customer = await MTParkingCustomer(model.localIdentifier, model.credentialType);
            if (customer == null)
                return (await SetCommonPropertyResponse(404, false, "Credentials not exist in DB"), null, null, null);

            var sessionDeferredPayment = await MTParkingDeferredPayment(session.SessionId, ally);
            if (sessionDeferredPayment == null)
                return (await SetCommonPropertyResponse(404, false, "Deferred Payment Not Found"), null, null, null);

            return (await SetCommonPropertyResponse(200, true), session, customer, sessionDeferredPayment);
        }

        private async Task<MTParkingEndedSession> InsertSessionEnded(SessionEndedNotificationRequestDto model, string ally, string maasAppId, string paymentStatus)
        {
            var sessionEndedNotification = this._mapper.Map<MTParkingEndedSession>(model);
            sessionEndedNotification.ActualStart = Convert.ToDateTime(model.actualStart);
            sessionEndedNotification.ActualEnd = Convert.ToDateTime(model.actualEnd);
            sessionEndedNotification.CreateDate = Utilities.TimeColombia();
            sessionEndedNotification.PaymentDate = Utilities.TimeColombia();
            sessionEndedNotification.AssumedExit = model.exitAssumed;
            sessionEndedNotification.Ally = ally;
            sessionEndedNotification.MaasAppId = maasAppId;
            sessionEndedNotification.PaymentStatus = paymentStatus;

            return await this._aplicationRepository.InsertAsync(sessionEndedNotification);
        }

        private async Task<MTParkingCreateSession> UpdateCreateSession(MTParkingCreateSession session, string maasAppId)
        {
            session.MaasAppId = maasAppId;
            session.EndedSession = true;
            return await this._aplicationRepository.UpdateAsync(session);
        }

        private async Task UpdateDeferredPayment(List<TransactionDetail> transactions,
                                                 List<PWDeferredTransactionResponse>deferredTransactions,
                                                 MTParkingDeferredPayment entity)
        {
            entity.PaymentStatus = transactions[0].transactionStatus == SessionWorkFlow.SUCCESS.ToString() ? SessionWorkFlow.CONFIRMED.ToString() : transactions[0].transactionStatus;
            entity.AmountDeferred = transactions[0].transactionStatus == SessionWorkFlow.CANCELED.ToString() ? 0 : transactions[0].amount;
            await this._aplicationRepository.UpdateAsync(entity);

            if (transactions.Count > 1)
            {

                var transaction = new MTParkingDeferredPayment
                {
                    SessionId = entity.SessionId,
                    OrderUuid = transactions[1].orderUuid,
                    TransactionId = transactions[1].transactionId,
                    Amount = transactions[1].amount,
                    AmountDeferred = transactions[1].transactionStatus == SessionWorkFlow.CANCELED.ToString() ? 0 : transactions[1].amount,
                    PaymentStatus = transactions[1].transactionStatus == SessionWorkFlow.SUCCESS.ToString() ? SessionWorkFlow.CONFIRMED.ToString() : transactions[1].transactionStatus,
                    CreateDate = Utilities.TimeColombia(),
                    CognitoUserId = entity.CognitoUserId,
                    MaasAppId = transactions[1].maasAppId,
                    PwCustomerCardId = entity.PwCustomerCardId,
                    Ally = entity.Ally
                };

                await this._aplicationRepository.InsertAsync(transaction);
                return;
            }

            if(deferredTransactions.Count > 1)
            {
                var deferred = deferredTransactions.Where(x => x.Status == "REFUSED").FirstOrDefault();
                if (deferred != null)
                {
                    var transaction = new MTParkingDeferredPayment
                    {
                        SessionId = entity.SessionId,
                        OrderUuid = await GetPWOrder(Convert.ToInt32(deferred.PwResponseTransactionId)),
                        TransactionId = deferred.PwResponseTransactionId,
                        Amount = deferred.DeferredAmount,
                        AmountDeferred = 0M ,
                        PaymentStatus = SessionWorkFlow.PENDING_CONFIRMATION.ToString(),
                        CreateDate = Utilities.TimeColombia(),
                        CognitoUserId = entity.CognitoUserId,
                        MaasAppId = deferred.MaasAppId,
                        PwCustomerCardId = deferred.PwCustomerCardId,
                        Ally = entity.Ally
                    };

                    await this._aplicationRepository.InsertAsync(transaction);
                    return;
                }
            }
        }

        private async Task UpdateMtDeferredPaymentPaid(string sessionId, string ally)
        {
            var mtDeferredPayment = await MTParkingDeferredPayment(sessionId, ally);
            mtDeferredPayment.PaymentStatus = SessionWorkFlow.CANCELED.ToString();

            await this._aplicationRepository.UpdateEntityNotTrackingAsync(mtDeferredPayment);
        }


        private async Task UpdateDeferredPayment(MTParkingDeferredPayment entity)
        {
            entity.AmountDeferred = 0M;
            await this._aplicationRepository.UpdateAsync(entity);
        }

        private PWExecuteDeferredPaymentRequestAppDto SetExecuteDeferred(string cognitoUserId,
                                                                         string order_uuid,
                                                                         string reference,
                                                                         decimal amount,
                                                                         bool confirm)
        {
            return new PWExecuteDeferredPaymentRequestAppDto()
            {
                cognitoUserId = cognitoUserId,
                order_uuid = order_uuid,
                reference = reference,
                amountDebit = amount.ToString(),
                confirm = confirm,
            };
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
                await this._sessionNotificationsRequestBusiness.SessionNotificationsRequestBusinessAsync("SessionEndedNotificationBusinessAsync", JsonConvert.SerializeObject(result));

            return result;
        }

        private static decimal GetAmountDueDeferred(decimal amountPaid, decimal amountDue)
        {
            var amountDeferred = 0M;
            if (amountDue <= amountPaid)
                // El pago es exacto o mayor, no hay nada que diferir
                amountDeferred = 0;
            else if (amountDue > amountPaid)
                // El pago es menor al adeudado, se difiere la diferencia
                amountDeferred = amountDue - amountPaid;

            return Math.Ceiling(amountDeferred);
        }


        private static bool ValidatePaymentStatus(string paymentStatus)
        {
            var paymentsStatus = new List<string> { SessionWorkFlow.PAID.ToString(), SessionWorkFlow.PENDING.ToString() };
            if (string.IsNullOrEmpty(paymentStatus) || !paymentsStatus.Contains(paymentStatus.ToUpper()))
                return false;

            return true;
        }

        private async Task<MTParkingCreateSession> MTParkingCreateSession(SessionEndedNotificationRequestDto model, string ally)
        {
            Expression<Func<MTParkingCreateSession, bool>> ex = e => e.SessionId == model.sessionId &&
                                                          e.LocalIdentifier == model.localIdentifier &&
                                                          e.CredentialType == model.credentialType &&
                                                          e.Ally == ally;
            return await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
        }

        private async Task<MTParkingCustomer> MTParkingCustomer(string localIdentifier, string credentialType)
        {
            Expression<Func<MTParkingCustomer, bool>> ez = e => e.LocalIdentifier == localIdentifier && e.Type == credentialType && e.Enabled;
            return await this._aplicationRepository.GetFirstOrDefaultAsync(ez);
        }

        private async Task<MTParkingDeferredPayment> MTParkingDeferredPayment(string sessionId, string ally)
        {
            Expression<Func<MTParkingDeferredPayment, bool>> ey = e => e.SessionId == sessionId && e.Ally == ally;
            return await this._aplicationRepository.GetFirstOrDefaultAsync(ey);
        }

        private static string MaasAppIdToUpdate(List<TransactionDetail> transactions)
        {
            if (transactions.Count == 1)
                return transactions[0].maasAppId;
            else
            {
                if (transactions[0].transactionStatus == SessionWorkFlow.CANCELED.ToString())
                    return transactions[1].maasAppId;
                else
                    return transactions[0].maasAppId;
            }

        }

        private static string TransactionIdToUpdate(List<TransactionDetail> transactions)
        {
            if (transactions == null || transactions.Count == 0)
                return string.Empty;

            if (transactions.Count == 1)
                return transactions[0].transactionId;
            else
                return transactions[1].transactionId;
        }

        private void SendNotificationPaymentAlly(string ally,
                                                 SessionEndedNotificationRequestDto model,
                                                 MTParkingCustomer customer,
                                                 decimal amountDeferred,
                                                 decimal amountSurcharge,
                                                 string maasAppId,
                                                 string transactionId)
        {

            var requestModel = this._mapperExplicit.SetSendNotificationPaymentRequest(customer.CognitoUserId,
                                                                                      model.placeId,
                                                                                      model.quoteId,
                                                                                      DateTime.UtcNow,
                                                                                      maasAppId,
                                                                                      model.localIdentifier,
                                                                                      model.credentialType,
                                                                                      model.taxIncluded,
                                                                                      Convert.ToDouble(amountDeferred),
                                                                                      Convert.ToDouble(amountSurcharge),
                                                                                      model.sessionId,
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
                await accountingService.AccountingPaymentInvoiceRequestDtoAsync(customer.CognitoUserId, model.sessionId, transactionId);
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

        public async Task<string> GetPWOrder(int transactionId)
        {
            Expression<Func<PWExecuteOrderTcClient, bool>> um = e => e.PwResponseTransactionId == transactionId.ToString();

            var transaction = await this._aplicationRepository.GetFirstOrDefaultAsync(um);

            return transaction?.OrderUuid;
        }


        #endregion

    }
}


//sessionId(uuid, REQUIRED): Identificador único de la sesión de estacionamiento.
//quoteId (uuid, REQUIRED): Identificador único de la cotización utilizada para confirmar el pago de la sesión de estacionamiento.
//placeId (uuid, REQUIRED): Identificador único de la ubicación del estacionamiento.
//actualStart (datetime, REQUIRED): Marca de tiempo en UTC cuando la actividad comenzó.
//actualEnd (datetime, REQUIRED): Marca de tiempo en UTC cuando la actividad terminó.
//credentialType (enum, REQUIRED): Tipo de credencial utilizada. Posibles valores:

//    LICENSE_PLATE: Placa fija utilizada para identificar un vehículo específico.
//    TICKET: Ticket impreso, generalmente de un solo uso.
//    ETICKET: Equivalente digital de un ticket en papel.
//    BARCODE: Código de barras o patrón QR.
//    BLUETOOTH: Chip de identificación Bluetooth o BLE.
//    PERMIT: Credencial en forma de etiqueta adhesiva o indicador visible.
//    QR_CODE: Código QR(Quick Reference).

//localIdentifier(str, REQUIRED): Valor específico de la credencial identificada.
//currency (string, REQUIRED): Moneda del importe, utilizando el estándar ISO-4217.
//amountPaid (float, REQUIRED): Importe pagado por la estancia.
//amountDue (float, REQUIRED): Importe pendiente de pago por la estancia.
//taxIncluded (boolean, REQUIRED): Indica si el importe incluye impuestos o no.
//assumedExit (boolean, REQUIRED): Indica si la salida del vehículo es asumida manual o automáticamente (True) o si fue identificada (False).
//paymentStatus (PaymentStatusEnum, REQUIRED): Estado del pago. Posibles valores:

//    PENDING: Se necesita confirmación del pago.
//    PAID: Sesión de estacionamiento ya pagada.
//    NOT_REQUIRED: No se requiere pago.
