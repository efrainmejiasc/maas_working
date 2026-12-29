using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Data.ContextDb;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using static Vettica.Maas.App.MTParking.Common.Application.EnumCommon;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class UpdateTablesAfterPaymentRecoveryBussiness : IUpdateTablesAfterPaymentRecoveryBussiness
    {
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IMapper _mapper;

        public UpdateTablesAfterPaymentRecoveryBussiness(IMapper mapper,
                                                         IAplicationRepository aplicationRepository)
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<UpdateTablesAfterPaymentRecoveryResponseDto> UpdateTablesAfterPaymentRecoveryAsync(
            UpdateTablesAfterPaymentRecoveryRequestDto model)
        {
            var responseItems = new List<UpdateTablesAfterPaymentRecoveryResponse>();

            foreach (var item in model.data)
            {
                // Validación del encabezado del item
                if (string.IsNullOrWhiteSpace(item.maasAppIdRequest) || item.amountDebit <= 0 || item.details == null || !item.details.Any())
                {

                    responseItems.Add(SetDetailResponse(item.maasAppIdRequest,
                                                        item.maasAppIdParentRequest,
                                                        400,
                                                        "El encabezado de la solicitud es inválido."));
                    // Pasamos al siguiente item del encabezado
                    continue;
                }

                //Obtenemos el registro de final de session en parking
                var endedSession = await GetMTParkingEndedSessionsAsync(item.maasAppIdRequest, item.maasAppIdParentRequest);
                if (endedSession == null)

                {
                    responseItems.Add(SetDetailResponse(item.maasAppIdRequest,
                                                        item.maasAppIdParentRequest,
                                                        404,
                                                        "No se encontró registro en MTParkingEndedSession"));
                    // Pasamos al siguiente item del encabezado
                    continue;
                }

                //Obtenemos el registro de final de session en parking
                var createSession = await GetMTParkingCreateSessionsAsync(endedSession.SessionId,endedSession.Ally);
                if (createSession == null)

                {
                    responseItems.Add(SetDetailResponse(item.maasAppIdRequest,
                                                        item.maasAppIdParentRequest,
                                                        404,
                                                        "No se encontró registro en MTParkingCreateSession"));
                    // Pasamos al siguiente item del encabezado
                    continue;
                }

                //Obtenemos el registro de pago de session en parking
                var paymentSession = await GetMTParkingDeferredPaymentAsync(endedSession.SessionId,endedSession.Ally);
                if (paymentSession == null)

                {
                    responseItems.Add(SetDetailResponse(item.maasAppIdRequest,
                                                        item.maasAppIdParentRequest,
                                                        404,
                                                        "No se encontró registro en MTParkingDeferredPayment"));
                    // Pasamos al siguiente item del encabezado
                    continue;
                }

                //Obtenemos la transaccion de la solicitud del modelo que debemos actualizar
                var transactionToUpdate = TransactionToUpdate(item);
                if (transactionToUpdate == null)
                {
                    // Manejar el caso donde no se pudo determinar qué transacción actualizar
                    responseItems.Add(SetDetailResponse(item.maasAppIdRequest,
                                                        item.maasAppIdParentRequest,
                                                        400,
                                                        "No se pudo determinar la transacción a actualizar."));
                    // Pasamos al siguiente item del encabezado
                    continue;
                }

                var resultUpdate = await ProccesToUpdateParkingTables(item, createSession, endedSession, paymentSession);
                if (resultUpdate != null)
                    responseItems.Add(resultUpdate);
                else
                    responseItems.Add(SetDetailResponse(item.maasAppIdRequest,
                                                        item.maasAppIdParentRequest,
                                                        422,
                                                        "No se pudo actualizar las tablas de sesion"));

            }

            return SetResponse(200, true, "Proceso completado: Verificar los detalles.", responseItems);
        }


        #region METODOS_PRIVADOS

        private async Task<UpdateTablesAfterPaymentRecoveryResponse>  ProccesToUpdateParkingTables(UpdateTablesAfterPaymentRecoveryRequest item,
                                                                                                   MTParkingCreateSession createSession, 
                                                                                                   MTParkingEndedSession endedSession,
                                                                                                   MTParkingDeferredPayment paymentSession)
        {
            var amountFinal = endedSession.AmountDue - endedSession.AmountPaid;
            if( amountFinal <= 0 || endedSession.PaymentStatus.Contains(SessionWorkFlow.PAID.ToString()))
                return SetDetailResponse(item.maasAppIdRequest,
                                         item.maasAppIdParentRequest,
                                         422,
                                         "La session contiene datos no validos",
                                         endedSession.SessionId,
                                         endedSession.PaymentStatus) ;


            //Caso cuando el monto de la transaccion a confirmar es igual al monto final de la session
            if (createSession.Amount == amountFinal)
            {
                var transaction = item.details.FirstOrDefault(x => x.status == SessionWorkFlow.CONFIRMED.ToString());
                if (transaction == null)
                    return SetDetailResponse(item.maasAppIdRequest,
                                             item.maasAppIdParentRequest,
                                             404,
                                             "No se encontró la transaccion dentro del detalle [0]-001");

                //Caso cuando se confirma el preautorizado
                if (transaction.maasAppId == endedSession.MaasAppId)
                {
                    await UpdateConfirmTablesSessionAsync(transaction, endedSession, paymentSession);
                }
                //Caso cuando se hace un debito directo
                else
                {
                    await UpdateConfirmTablesSessionAsync(transaction, createSession, endedSession, paymentSession);
                }

                return SetDetailResponse(transaction.maasAppId, transaction.maasAppIdParent, 200, "Actualizacion exitosa", endedSession.SessionId, SessionWorkFlow.CONFIRMED.ToString());
            }
            // Caso cuando el monto de la transaccion a confirmar es menor al monto final de la session,
            // se actualiza la session y se crea un nuevo registro en la tabla de pagos diferidos para el monto restante
            else if (createSession.Amount < amountFinal && string.IsNullOrEmpty(item.maasAppIdParentRequest))
            {
                var transaction = item.details?.Skip(0).FirstOrDefault();
                var transactionDerived = item.details?.Skip(1).FirstOrDefault();

                if (transaction == null || transactionDerived.status != SessionWorkFlow.CONFIRMED.ToString())
                    return SetDetailResponse(item.maasAppIdRequest,
                                             item.maasAppIdParentRequest,
                                             404,
                                             "No se encontró la transaccion dentro del detalle o no contiene el resultado esperado [0]-002");

                //Caso cuando se confirma el preautorizado
                if (transaction.maasAppId == endedSession.MaasAppId)
                {
                    await UpdateConfirmTablesSessionAsync(transaction, endedSession, paymentSession);
                }
                //Caso cuando se hace un debito directo
                else
                {
                    await UpdateConfirmTablesSessionAsync(transaction, createSession, endedSession, paymentSession);
                }

                if (transactionDerived != null &&  transactionDerived.status == SessionWorkFlow.CONFIRMED.ToString())
                {
                    await InsertNewMTParkingDeferredPaymentAsync(transactionDerived, paymentSession);
                }
                else
                {
                    return SetDetailResponse(transaction.maasAppId, transaction.maasAppId, 200, "Actualizacion Incompleta", endedSession.SessionId, SessionWorkFlow.PENDING.ToString());
                }

                return SetDetailResponse(transactionDerived.maasAppId, transaction.maasAppId, 200, "Actualizacion exitosa", endedSession.SessionId, SessionWorkFlow.CONFIRMED.ToString());
            }
            //Caso cuando el monto de la transaccion a confirmar es menor al monto final de la session, pero ya existe un maasAppIdParentRequest,
            //lo que indica que ya se hizo una actualizacion previa, 
            else if (createSession.Amount < amountFinal && !string.IsNullOrEmpty(item.maasAppIdParentRequest))
            {
                var transaction = item.details.FirstOrDefault(x => x.status == SessionWorkFlow.CONFIRMED.ToString());
                if (transaction == null)
                    return SetDetailResponse(item.maasAppIdRequest,
                                             item.maasAppIdParentRequest,
                                             404,
                                             "No se encontró la transaccion dentro del detalle [0]-003");

                await UpdateConfirmTablesSessionAsync(transaction, createSession, endedSession, paymentSession);

                return SetDetailResponse(transaction.maasAppId, transaction.maasAppIdParent, 200, "Actualizacion exitosa", endedSession.SessionId, SessionWorkFlow.CONFIRMED.ToString());
            }
            //Caso cuando el monto de la transaccion a confirmar es mayor al monto final de la session,
            else if (createSession.Amount > amountFinal) 
            {
                var transaction = item.details?.Skip(0).FirstOrDefault();
                var transactionDerived = item.details?.Skip(1).FirstOrDefault();

                if (transaction == null || transaction.status != SessionWorkFlow.CANCELED.ToString())
                    return SetDetailResponse(item.maasAppIdRequest,
                                             item.maasAppIdParentRequest,
                                             404,
                                             "No se encontró la transaccion dentro del detalle o no contiene el resultado esperado [0]-004");

                await UpdateCanceledMTParkingDeferredPaymentAsync(paymentSession);

                if (transactionDerived == null || transactionDerived.status != SessionWorkFlow.CONFIRMED.ToString())
                    return SetDetailResponse(item.maasAppIdRequest,
                                            item.maasAppIdParentRequest,
                                            404,
                                            "No se encontró la transaccion dentro del detalle o no contiene el resultado esperado [1]-004");

                await UpdateConfirmTablesSessionAsync(transaction, transactionDerived,createSession, endedSession, paymentSession);

                return SetDetailResponse(transactionDerived.maasAppId, transaction.maasAppId, 200, "Actualizacion exitosa", endedSession.SessionId, SessionWorkFlow.CONFIRMED.ToString());
            }

            return null;
        }


        private async Task UpdateConfirmTablesSessionAsync(TransactionsDetailsRequest transaction,
                                                           MTParkingEndedSession endedSession,
                                                           MTParkingDeferredPayment paymentSession) 
        {
            endedSession.PaymentStatus = transaction.status == SessionWorkFlow.CONFIRMED.ToString() ? SessionWorkFlow.PAID_REQUEST_CLIENT.ToString() : endedSession.PaymentStatus;
            paymentSession.PaymentStatus = transaction.status == SessionWorkFlow.CONFIRMED.ToString() ? SessionWorkFlow.CONFIRMED.ToString():paymentSession.PaymentStatus;
            paymentSession.OrderUuid = string.IsNullOrEmpty(transaction.order_uuid) ? transaction.order_uuid :
                                       await GetPWOrder(Convert.ToInt32(transaction.pwResponseTransactionId));
            paymentSession.TransactionId = transaction.pwResponseTransactionId;
            paymentSession.PwCustomerCardId = transaction.pwCustomerCardId;
            paymentSession.AmountDeferred = transaction.status == SessionWorkFlow.CONFIRMED.ToString() ? Convert.ToDecimal(transaction.deferredAmountDebit) : paymentSession.AmountDeferred;
            await UpdateEntityAsync(endedSession);
            await UpdateEntityAsync(paymentSession);
        }

        private async Task UpdateConfirmTablesSessionAsync(TransactionsDetailsRequest transaction,
                                                           MTParkingCreateSession createSession,
                                                           MTParkingEndedSession endedSession,
                                                           MTParkingDeferredPayment paymentSession)
        {
            createSession.MaasAppId = transaction.maasAppId;
            endedSession.MaasAppId = transaction.maasAppId;
            endedSession.PaymentStatus = transaction.status == SessionWorkFlow.CONFIRMED.ToString() ? SessionWorkFlow.PAID_REQUEST_CLIENT.ToString() : endedSession.PaymentStatus;
            paymentSession.MaasAppId = transaction.maasAppId;
            paymentSession.PaymentStatus = transaction.status == SessionWorkFlow.CONFIRMED.ToString() ? SessionWorkFlow.CONFIRMED.ToString() : paymentSession.PaymentStatus;
            paymentSession.OrderUuid = string.IsNullOrEmpty(transaction.order_uuid) ? transaction.order_uuid :
                                       await GetPWOrder(Convert.ToInt32(transaction.pwResponseTransactionId));
            paymentSession.TransactionId = transaction.pwResponseTransactionId;
            paymentSession.PwCustomerCardId = transaction.pwCustomerCardId;
            paymentSession.AmountDeferred = transaction.status == SessionWorkFlow.CONFIRMED.ToString() ? Convert.ToDecimal(paymentSession.Amount) : 0m;
            await UpdateEntityAsync(createSession);
            await UpdateEntityAsync(endedSession);
            await UpdateEntityAsync(paymentSession); 
        }

        private async Task UpdateConfirmTablesSessionAsync(TransactionsDetailsRequest transaction,
                                                           TransactionsDetailsRequest transactionDerived,
                                                           MTParkingCreateSession createSession,
                                                           MTParkingEndedSession endedSession,
                                                           MTParkingDeferredPayment paymentSession)
        {
            createSession.MaasAppId = transactionDerived.maasAppId;
            endedSession.MaasAppId = transactionDerived.maasAppId;
            endedSession.PaymentStatus = transactionDerived.status == SessionWorkFlow.CONFIRMED.ToString() ? SessionWorkFlow.PAID_REQUEST_CLIENT.ToString() : endedSession.PaymentStatus;
            await UpdateEntityAsync(createSession);
            await UpdateEntityAsync(endedSession);
            await InsertNewMTParkingDeferredPaymentAsync(transactionDerived, paymentSession);

        }

        private async Task InsertNewMTParkingDeferredPaymentAsync (TransactionsDetailsRequest transactionDerived,
                                                                   MTParkingDeferredPayment paymentSession)
        {
            var newPaymentSession = MapToMTParkingDeferredPayment(transactionDerived, paymentSession.CognitoUserId, paymentSession.SessionId, paymentSession.Ally);
            await this._aplicationRepository.InsertAsync(newPaymentSession);
        }

        private async Task UpdateCanceledMTParkingDeferredPaymentAsync (MTParkingDeferredPayment paymentSession)
        {
            paymentSession.PaymentStatus = SessionWorkFlow.CANCELED.ToString();
            paymentSession.AmountDeferred = 0m;
            await UpdateEntityAsync(paymentSession);
        }

        private async Task<MTParkingEndedSession> GetMTParkingEndedSessionsAsync(string maasAppId, string? maasAppIdParent)
        {
            var session = new MTParkingEndedSession();
            Expression<Func<MTParkingEndedSession, bool>> ex = e => e.MaasAppId == maasAppId;
            session =  await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            if (session == null && !string.IsNullOrEmpty(maasAppIdParent))
            {
                ex = e => e.MaasAppId == maasAppIdParent;
                session =  await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            }

            return session;
        }

        private async Task<MTParkingCreateSession> GetMTParkingCreateSessionsAsync(string sessionId, string ally)
        {
            Expression<Func<MTParkingCreateSession, bool>> ex = e => e.SessionId == sessionId && e.Ally == ally;
            var session = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            return session;
        }


        private async Task<MTParkingDeferredPayment>  GetMTParkingDeferredPaymentAsync(string sessionId, string ally)
        {
            Expression<Func<MTParkingDeferredPayment, bool>> ex = e => e.SessionId == sessionId && e.Ally == ally && e.PaymentStatus.Contains("PENDING") ;
            var payment = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            if (payment == null)
            {
                ex = e => e.SessionId == sessionId && e.Ally == ally;
                payment = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            }

            return payment;
        }

        private TransactionsDetailsRequest TransactionToUpdate(UpdateTablesAfterPaymentRecoveryRequest item)
        {
            if (item.details == null || item.details.Count == 0)
                return null;

            if (item.details.Count == 1)
            {
                return item.details.First();
            }

            // Si hay más de 1 detail
            var confirmedItems = item.details.Where(d => d.status?.ToUpper() == SessionWorkFlow.CONFIRMED.ToString()).ToList();
            var canceledItems = item.details.Where(d => d.status?.ToUpper() == SessionWorkFlow.CANCELED.ToString()).ToList();
            var errorRecoveryItems = item.details.Where(d => d.status?.ToUpper() == SessionWorkFlow.ERROR_RECOVERY.ToString()).ToList();

            // Caso 1: Ambos CONFIRMED → mayor deferredAmountDebit
            if (confirmedItems.Count == 2)
                return confirmedItems.OrderByDescending(d => d.deferredAmountDebit ?? 0).First();

            // Caso 2: Uno CONFIRMED y uno CANCELED → CONFIRMED
            if (confirmedItems.Count == 1 && canceledItems.Count == 1)
                return confirmedItems.First();

            // Caso 3: Uno CANCELED y uno ERROR_RECOVERY → CANCELED
            if (canceledItems.Count == 1 && errorRecoveryItems.Count == 1)
                return canceledItems.First();

            // Ningún caso aplica → no se puede determinar
            return null;
        }

        public async Task<T> UpdateEntityAsync<T>(T entity) where T : class
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            return await _aplicationRepository.UpdateEntityNotTrackingAsync(entity);
        }

        private UpdateTablesAfterPaymentRecoveryResponseDto SetResponse(int httpCode,
                                                                        bool statusRequest,
                                                                        string moreInformation,
                                                                        List<UpdateTablesAfterPaymentRecoveryResponse> data = null)
        {
            return new UpdateTablesAfterPaymentRecoveryResponseDto
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation,
                data = data
            };
        }

        private UpdateTablesAfterPaymentRecoveryResponse SetDetailResponse(string maasAppId, 
                                                                           string maasAppIdParent,
                                                                           int code,
                                                                           string message,
                                                                           string sessionId = "",
                                                                           string paymentStatus = "")
        {

            return new UpdateTablesAfterPaymentRecoveryResponse
            {
                maasAppId = maasAppId,
                maasAppIdParent = maasAppIdParent,
                details = new TransactionsDetailsResponse
                {
                    sessionId = sessionId,
                    paymentStatus = paymentStatus,
                    code = code,
                    message = message
                }
            };

        }

        public static MTParkingDeferredPayment MapToMTParkingDeferredPayment(TransactionsDetailsRequest item,
                                                                             string cognitoUserId,
                                                                             string sessionId,
                                                                             string ally)
        {
            return new MTParkingDeferredPayment
            {
                SessionId = sessionId,
                Amount = item.deferredAmount,
                AmountDeferred = Convert.ToDecimal(item.deferredAmountDebit),
                MaasAppId = item.maasAppId,
                PaymentStatus = item.status,
                OrderUuid = item.order_uuid,
                TransactionId = item.pwResponseTransactionId,
                CreateDate = DateTime.Now,
                CognitoUserId = cognitoUserId,
                PwCustomerCardId = item.pwCustomerCardId,
                Ally = ally
            };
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

