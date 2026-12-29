using Microsoft.EntityFrameworkCore;
using Vettica.Maas.App.PWPaymentsCard.Data.ContextDb;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

namespace Vettica.Maas.App.PWPaymentsCard.Data.Repositories
{
    public class MTParkingRepository : IMTParkingRepository
    {
        private readonly ApplicationContext _applicationContext;
        public MTParkingRepository(ApplicationContext applicationContext)
        {
            this._applicationContext = applicationContext;
        }


        public async Task<List<MTCustomerParkingSessionInfo>> RetrieveCustomerParkingSessionInfoAsync(string cognitoUserId)
        {
            var result = await (from p in this._applicationContext.MTParkingCustomer
                                join c in this._applicationContext.MTParkingCreateSession on
                                                p.LocalIdentifier equals c.LocalIdentifier
                                join e in this._applicationContext.MTParkingEndedSession on
                                                c.SessionId equals e.SessionId
                                where p.CognitoUserId == cognitoUserId &&
                                (!c.EndedSession || e.PaymentStatus == "PENDING")
                                group new { p, c, e } by new
                                {
                                    p.LocalIdentifier,
                                    c.SessionId,
                                    c.PlaceId,
                                    c.ActualStart,
                                    c.EndedSession,
                                    e.PaymentStatus,
                                    Amount = e.AmountDue - e.AmountPaid
                                } into g
                                select new MTCustomerParkingSessionInfo
                                {
                                    LocalIdentifier = g.Key.LocalIdentifier,
                                    SessionId = g.Key.SessionId,
                                    PlaceId = g.Key.PlaceId,
                                    ActualStart = g.Key.ActualStart,
                                    EndedSession = g.Key.EndedSession,
                                    PaymentStatus = g.Key.PaymentStatus,
                                    Amount = g.Key.Amount
                                }).ToListAsync();

            return result;

        }


        public async Task<List<PWCustomerCard>> FilterCardsWithoutActiveServiceAsync(List<PWCustomerCard> pwCustomerCards, List<string> cognitoUserIds)
        {
            var cognitosWithActiveService = await (from p in this._applicationContext.MTParkingCustomer
                                                   join c in this._applicationContext.MTParkingCreateSession on
                                                                   p.LocalIdentifier equals c.LocalIdentifier
                                                   join e in this._applicationContext.MTParkingEndedSession on
                                                                   c.SessionId equals e.SessionId
                                                   where cognitoUserIds.Contains(p.CognitoUserId) &&
                                                          (!c.EndedSession || e.PaymentStatus.Contains("PENDING"))
                                                   select p.CognitoUserId).Distinct().ToListAsync();

            var result = pwCustomerCards.Where(card => !cognitosWithActiveService.Contains(card.CognitoUserId)).ToList();

            return result;
        }
    }
}
