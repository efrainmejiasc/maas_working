using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Data.ContextDb;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.Models;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Data.Repositories
{
    public class ParkingSessionRepository : IParkingSessionRepository
    {
        private readonly ApplicationContext _db;
        public ParkingSessionRepository (ApplicationContext db)
        {
            this._db = db;
        }

        public async Task<List<InfoSessionsJoinModel>> InfoSessionToAccountingInvoicePaymentRequestAsync(int restrictionDays)
        {
            var infoSessionsJoinRequest = await (from cs in this._db.MTParkingCreateSession
                                                 join es in this._db.MTParkingEndedSession on
                                                 new { cs.SessionId, cs.Ally } equals new { es.SessionId, es.Ally }
                                                 where cs.EndedSession &&
                                                       es.PaymentStatus.Contains("PAID_") &&
                                                       es.CreateDate >= DateTime.Now.AddDays(-restrictionDays)
                                                 orderby es.CreateDate descending
                                                 let amountDebit = this._db.MTParkingDeferredPayment
                                                                        .Where(x => x.SessionId == cs.SessionId &&
                                                                               x.PaymentStatus == "CONFIRMED")
                                                                        .Sum(x => x.AmountDeferred)
                                                 let tieneDeferredConfirmed = this._db.MTParkingDeferredPayment
                                                                                .Any(x => x.SessionId == cs.SessionId &&
                                                                                      x.PaymentStatus == "CONFIRMED")
                                                 // Obtener un solo registro de deferred payment (el primero)
                                                 let primerDeferred = this._db.MTParkingDeferredPayment
                                                                           .Where(x => x.SessionId == cs.SessionId &&
                                                                                  x.PaymentStatus == "CONFIRMED")
                                                                           .FirstOrDefault()
                                                 where !this._db.MTAccountingPaymentInvoice.Any(inv => inv.SessionId == cs.SessionId) &&
                                                       tieneDeferredConfirmed &&  // Debe tener al menos un pago diferido CONFIRMED
                                                       amountDebit == es.AmountDue  // La suma debe ser igual a AmountDue
                                                 select new InfoSessionsJoinModel
                                                 {
                                                     SessionId = cs.SessionId,
                                                     MaasAppId = es.MaasAppId,
                                                     CognitoUserId = primerDeferred != null ? primerDeferred.CognitoUserId : null,
                                                     TransactionId = primerDeferred != null ? primerDeferred.TransactionId : null,
                                                     PlaceId = cs.PlaceId,
                                                     CredentialType = cs.CredentialType,
                                                     LocalIdentifier = cs.LocalIdentifier,
                                                     EndedSession = cs.EndedSession,
                                                     Ally = cs.Ally,
                                                     ActualStart = cs.ActualStart,
                                                     ActualEnd = es.ActualEnd,
                                                     PaymentStatus = es.PaymentStatus,
                                                     InitialAmount = Convert.ToDecimal(cs.Amount),
                                                     FinalAmount = es.AmountDue - es.AmountPaid,
                                                     AmountDebit = amountDebit
                                                 }).ToListAsync();

            return infoSessionsJoinRequest;
        }

        public async Task<InfoSendNotificationPaymentModel> InfoSendNotificationPaymentRequestAsync (string maasAppId)
        {


            var sendNotificationPaymentRequestDto = await (from customer in this._db.MTParkingCustomer 
                                                           join createSession in this._db.MTParkingCreateSession on 
                                                                customer.LocalIdentifier equals createSession.LocalIdentifier 
                                                           join endedSession in this._db.MTParkingEndedSession on 
                                                                createSession.SessionId equals endedSession.SessionId
                                                            where createSession.MaasAppId == maasAppId &&
                                                                  createSession.EndedSession
                                                           select new InfoSendNotificationPaymentModel
                                                           {
                                                               cognitoUserId = customer.CognitoUserId,
                                                               externalId = customer.ExternalId,
                                                               customerId = customer.MTParkingCustomerId.ToString(),
                                                               sessionId = createSession.SessionId,
                                                               type = createSession.CredentialType,
                                                               localIdentifier = createSession.LocalIdentifier,
                                                               name = customer.Name,
                                                               surName = customer.SurName,
                                                               identificationType = customer.IdentificationType,
                                                               identificationNumber = customer.IdentificationNumber,
                                                               email = customer.Email,
                                                               placeId = createSession.PlaceId,
                                                               quoteId = endedSession.QuoteId,
                                                               issuanceTime = DateTime.Now,
                                                               transactionId = this._db.PWTransaction.Where(x=> x.MaasAppId == maasAppId).FirstOrDefault().PwTransactionId.ToString(),
                                                               currency = "COP",
                                                               taxIncluded = endedSession.TaxIncluded,
                                                               totalAmount = (Convert.ToDouble(endedSession.AmountDue) - Convert.ToDouble(endedSession.AmountPaid)),
                                                               type1 = "BASE",
                                                               amount1 = 0, 
                                                               type2 = "SURCHARGE",
                                                               amount2 = 0,
                                                               ally = createSession.Ally

                                                           }).FirstOrDefaultAsync();


            return sendNotificationPaymentRequestDto;
        }
    }
}
