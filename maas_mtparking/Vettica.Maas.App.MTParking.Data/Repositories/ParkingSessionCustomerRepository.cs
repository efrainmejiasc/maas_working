using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Vettica.Maas.App.MTParking.Data.ContextDb;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Data.Repositories
{
    public class ParkingSessionCustomerRepository : IParkingSessionCustomerRepository
    {
        private readonly ApplicationContext _db;
        public ParkingSessionCustomerRepository(ApplicationContext db)
        {
            this._db = db;
        }



        public async Task<List<MTParkingCreateSession>> RetrieveParkingCustomerServiceActive(string credentialType, string identifier)
        {
            var data = await this._db.MTParkingCreateSession.Where(e => e.LocalIdentifier == identifier && e.CredentialType == credentialType && !e.EndedSession).
                                                              OrderByDescending(e => e.CreateDate).
                                                              ToListAsync();

            return data;

        }

        public async Task<List<RetrieveParkingCustomerServiceEndedLastResponse>> RetrieveParkingCustomerServiceEndedLast(string credentialType, string identifier)
        {
            var data = await (
                              from cs in _db.MTParkingCreateSession
                              join es in _db.MTParkingEndedSession on cs.SessionId equals es.SessionId
                              join pc in _db.MTParkingCustomer on cs.LocalIdentifier equals pc.LocalIdentifier
                              where cs.CredentialType == credentialType
                              && cs.LocalIdentifier == identifier
                              && cs.EndedSession
                              group new { cs, es, pc } by new
                              {
                                  cs.SessionId,
                                  cs.PlaceId,
                                  cs.PlaceName,
                                  cs.CredentialType,
                                  cs.LocalIdentifier,
                                  cs.ActualStart,
                                  CreateDateCS = cs.CreateDate,
                                  CreateDateES = es.CreateDate,
                                  cs.EndedSession,
                                  es.ActualEnd,
                                  es.AmountPaid,
                                  es.AmountDue,
                                  es.AssumedExit,
                                  es.PaymentStatus,
                                  es.MaasAppId,
                                  es.PaymentDate,
                                  pc.CustomerName
                              } into g
                              orderby g.Key.CreateDateES descending
                              select new RetrieveParkingCustomerServiceEndedLastResponse
                              {
                                  SessionId = g.Key.SessionId,
                                  PlaceId = g.Key.PlaceId,
                                  PlaceName = g.Key.PlaceName,
                                  CredentialType = g.Key.CredentialType,
                                  LocalIdentifier = g.Key.LocalIdentifier,
                                  ActualStart = g.Key.ActualStart,
                                  CreateDate = g.Key.CreateDateCS,
                                  EndedDate = g.Key.CreateDateES,
                                  EndedSession = g.Key.EndedSession,
                                  ActualEnd = g.Key.ActualEnd,
                                  AmountPaid = g.Key.AmountPaid,
                                  AmountDue = g.Key.AmountDue,
                                  AssumedExit = g.Key.AssumedExit,
                                  PaymentStatus = g.Key.PaymentStatus,
                                  MaasAppId = g.Key.MaasAppId,
                                  PaymentDate = g.Key.PaymentDate,
                                  CustomerName = g.Key.CustomerName

                              }).ToListAsync();

            var distinctData = data
          .GroupBy(x => x.SessionId)
          .Select(g => g.First())
          .ToList();

            return distinctData;

        }

        public async Task<List<RetrieveParkingCustomerServiceEndedLastResponse>> RetrieveSessionPendingByListSessionId(List<string> sessionId)
        {
            var data = await (from createSession in this._db.MTParkingCreateSession
                              join
                              endedSession in this._db.MTParkingEndedSession on
                              createSession.SessionId equals endedSession.SessionId
                              where
                              createSession.EndedSession &&
                              endedSession.PaymentStatus.ToUpper() == "PENDING" &&
                              createSession.Ally == endedSession.Ally &&
                              sessionId.Contains(createSession.SessionId)
                              orderby endedSession.CreateDate descending
                              select new RetrieveParkingCustomerServiceEndedLastResponse
                              {
                                  SessionId = createSession.SessionId,
                                  PlaceId = createSession.PlaceId,
                                  CredentialType = createSession.CredentialType,
                                  LocalIdentifier = createSession.LocalIdentifier,
                                  ActualStart = createSession.ActualStart,
                                  CreateDate = createSession.CreateDate,
                                  EndedDate = endedSession.CreateDate,
                                  EndedSession = createSession.EndedSession,
                                  ActualEnd = endedSession.ActualEnd,
                                  AmountPaid = endedSession.AmountPaid,
                                  AmountDue = endedSession.AmountDue,
                                  AssumedExit = endedSession.AssumedExit,
                                  PaymentStatus = endedSession.PaymentStatus,
                                  MaasAppId = endedSession.MaasAppId,
                                  PaymentDate = endedSession.PaymentDate,
                                  Ally = endedSession.Ally,
                                  QuoteId = endedSession.QuoteId

                              }).ToListAsync();

            return data;
        }


        public async Task<RetrieveDataCardCustomerDto> RetrieveDataCardCustomer(string maasAppId)
        {
            var data = await (from t in this._db.PWTransaction
                              join o in this._db.PWOrderTcClient
                                on t.PwResponseTransactionId equals o.Reference
                              join e in this._db.PWExecuteOrderTcClient
                                on o.PwResponseUuid equals e.OrderUuid
                              join c in this._db.PWCustomerCard
                                on e.PwCustomerCardId equals c.PwCustomerCardId
                              where t.MaasAppId == maasAppId
                              select new RetrieveDataCardCustomerDto
                              {
                                  CardLastFourNumber = c.CardLastFourNumber,
                                  CardBrand = c.PwResponseBrand
                              }).FirstOrDefaultAsync();
            return data;
        }



        public async Task<List<RetrieveCustomerWithSession>> RetrievePendingRecordsGreater1Day()
        {
            var oneDayAgo = DateTime.Now.AddDays(-1);

            var data = await (from createSession in this._db.MTParkingCreateSession
                              join
                              endedSession in this._db.MTParkingEndedSession on
                              createSession.SessionId equals endedSession.SessionId
                              join
                              customer in this._db.MTParkingCustomer on createSession.LocalIdentifier equals customer.LocalIdentifier
                              where
                              createSession.EndedSession &&
                              endedSession.PaymentStatus.ToUpper() == "PENDING" &&
                              endedSession.CreateDate <= oneDayAgo &&
                              customer.Enabled
                              orderby endedSession.CreateDate descending
                              select new RetrieveCustomerWithSession
                              {
                                  MTParkingCustomerId = customer.MTParkingCustomerId,
                                  CognitoUserId = customer.CognitoUserId,
                                  Name = customer.Name,
                                  SessionId = createSession.SessionId,
                                  PlaceId = createSession.PlaceId,
                                  CredentialType = createSession.CredentialType,
                                  LocalIdentifier = createSession.LocalIdentifier,
                                  ActualStart = createSession.ActualStart,
                                  CreateDate = createSession.CreateDate,
                                  EndedDate = endedSession.CreateDate,
                                  EndedSession = createSession.EndedSession,
                                  ActualEnd = endedSession.ActualEnd,
                                  AmountPaid = endedSession.AmountPaid,
                                  AmountDue = endedSession.AmountDue,
                                  AssumedExit = endedSession.AssumedExit,
                                  PaymentStatus = endedSession.PaymentStatus,
                                  MaasAppId = endedSession.MaasAppId,
                                  PaymentDate = endedSession.PaymentDate

                              }).ToListAsync();

            Console.WriteLine($"RESULTADOS RetrievePendingRecordsGreater1Day : " + JsonConvert.SerializeObject(data, Newtonsoft.Json.Formatting.Indented));

            return data;
        }

        public async Task<List<RetrieveCustomerWithSession>> RetrieveWithActiveService()
        {
            var data = await (from createSession in this._db.MTParkingCreateSession
                              join
                              endedSession in this._db.MTParkingEndedSession on
                              createSession.SessionId equals endedSession.SessionId
                              join
                              customer in this._db.MTParkingCustomer on createSession.LocalIdentifier equals customer.LocalIdentifier
                              where
                              !createSession.EndedSession &&
                              customer.Enabled
                              orderby endedSession.CreateDate descending
                              select new RetrieveCustomerWithSession
                              {
                                  MTParkingCustomerId = customer.MTParkingCustomerId,
                                  CognitoUserId = customer.CognitoUserId,
                                  Name = customer.Name,
                                  SessionId = createSession.SessionId,
                                  PlaceId = createSession.PlaceId,
                                  CredentialType = createSession.CredentialType,
                                  LocalIdentifier = createSession.LocalIdentifier,
                                  ActualStart = createSession.ActualStart,
                                  CreateDate = createSession.CreateDate,
                                  EndedDate = endedSession.CreateDate,
                                  EndedSession = createSession.EndedSession,
                                  ActualEnd = endedSession.ActualEnd,
                                  AmountPaid = endedSession.AmountPaid,
                                  AmountDue = endedSession.AmountDue,
                                  AssumedExit = endedSession.AssumedExit,
                                  PaymentStatus = endedSession.PaymentStatus,
                                  MaasAppId = endedSession.MaasAppId,
                                  PaymentDate = endedSession.PaymentDate

                              }).ToListAsync();

            Console.WriteLine($"RESULTADOS RetrieveWithActiveService : " + JsonConvert.SerializeObject(data, Newtonsoft.Json.Formatting.Indented));

            return data;
        }


        //public async Task<List<RetrieveCustomerWithSession>>CustomerToUnlocked()
        //{
        //    var data = await (from createSession in this._db.MTParkingCreateSession
        //                      join endedSession in this._db.MTParkingEndedSession on createSession.SessionId equals endedSession.SessionId
        //                      join customer in this._db.MTParkingCustomer on createSession.LocalIdentifier equals customer.LocalIdentifier
        //                      where createSession.EndedSession && !customer.Enabled
        //                      group new { createSession, endedSession, customer } by new { createSession.CredentialType, createSession.LocalIdentifier } into g
        //                      where !g.Any(x => x.endedSession.PaymentStatus.ToUpper() == "PENDING")
        //                      let lastSession = g.OrderByDescending(x => x.endedSession.CreateDate).FirstOrDefault()
        //                      select new RetrieveCustomerWithSession
        //                      {
        //                          MTParkingCustomerId = lastSession.customer.MTParkingCustomerId,
        //                          CognitoUserId = lastSession.customer.CognitoUserId,
        //                          Name = lastSession.customer.Name,
        //                          SessionId = lastSession.createSession.SessionId,
        //                          PlaceId = lastSession.createSession.PlaceId,
        //                          CredentialType = lastSession.createSession.CredentialType,
        //                          LocalIdentifier = lastSession.createSession.LocalIdentifier,
        //                          ActualStart = lastSession.createSession.ActualStart,
        //                          CreateDate = lastSession.createSession.CreateDate,
        //                          EndedDate = lastSession.endedSession.CreateDate,
        //                          EndedSession = lastSession.createSession.EndedSession,
        //                          ActualEnd = lastSession.endedSession.ActualEnd,
        //                          AmountPaid = lastSession.endedSession.AmountPaid,
        //                          AmountDue = lastSession.endedSession.AmountDue,
        //                          AssumedExit = lastSession.endedSession.AssumedExit,
        //                          PaymentStatus = lastSession.endedSession.PaymentStatus,
        //                          MaasAppId = lastSession.endedSession.MaasAppId,
        //                          PaymentDate = lastSession.endedSession.PaymentDate
        //                      }).ToListAsync();

        //    Console.WriteLine($"RESULTADOS CustomerToUnlocked : " + JsonConvert.SerializeObject(data, Newtonsoft.Json.Formatting.Indented));

        //    return data;
        //}
        public async Task<List<RetrieveCustomerWithSession>> CustomerToUnlocked()
        {
            // Paso 1: Filtrar datos iniciales y evitar "PENDING" en PaymentStatus
            var filteredData = await (from createSession in this._db.MTParkingCreateSession
                                      join endedSession in this._db.MTParkingEndedSession on createSession.SessionId equals endedSession.SessionId
                                      join customer in this._db.MTParkingCustomer on createSession.LocalIdentifier equals customer.LocalIdentifier
                                      where createSession.EndedSession && !customer.Enabled
                                      && endedSession.PaymentStatus != "PENDING"
                                      select new
                                      {
                                          createSession,
                                          endedSession,
                                          customer
                                      }).ToListAsync();

            // Paso 2 y 3: Agrupamiento en cliente y proyección
            var groupedData = filteredData
                              .GroupBy(x => new { x.createSession.CredentialType, x.createSession.LocalIdentifier })
                              .Select(g => g.OrderByDescending(x => x.endedSession.CreateDate).FirstOrDefault());

            var data = groupedData.Select(lastSession => new RetrieveCustomerWithSession
            {
                MTParkingCustomerId = lastSession.customer.MTParkingCustomerId,
                CognitoUserId = lastSession.customer.CognitoUserId,
                Name = lastSession.customer.Name,
                SessionId = lastSession.createSession.SessionId,
                PlaceId = lastSession.createSession.PlaceId,
                CredentialType = lastSession.createSession.CredentialType,
                LocalIdentifier = lastSession.createSession.LocalIdentifier,
                ActualStart = lastSession.createSession.ActualStart,
                CreateDate = lastSession.createSession.CreateDate,
                EndedDate = lastSession.endedSession.CreateDate,
                EndedSession = lastSession.createSession.EndedSession,
                ActualEnd = lastSession.endedSession.ActualEnd,
                AmountPaid = lastSession.endedSession.AmountPaid,
                AmountDue = lastSession.endedSession.AmountDue,
                AssumedExit = lastSession.endedSession.AssumedExit,
                PaymentStatus = lastSession.endedSession.PaymentStatus,
                MaasAppId = lastSession.endedSession.MaasAppId,
                PaymentDate = lastSession.endedSession.PaymentDate
            }).ToList();

            Console.WriteLine($"RESULTADOS CustomerToUnlocked : " + JsonConvert.SerializeObject(data, Newtonsoft.Json.Formatting.Indented));

            return data;
        }

        public async Task<List<RetrieveParkingCustomerServiceEndedLastResponse>> RetrieveSessionPendingByCredential(string identifier, string type)
        {
            var data = await (from createSession in this._db.MTParkingCreateSession
                              join
                              endedSession in this._db.MTParkingEndedSession on
                              createSession.SessionId equals endedSession.SessionId
                              join
                              customer in this._db.MTParkingCustomer on
                              createSession.LocalIdentifier equals customer.LocalIdentifier
                              where
                              createSession.EndedSession &&
                              endedSession.PaymentStatus.ToUpper() == "PENDING" &&
                              endedSession.LocalIdentifier == identifier &&
                              endedSession.CredentialType == type
                              orderby endedSession.CreateDate descending
                              select new RetrieveParkingCustomerServiceEndedLastResponse
                              {
                                  SessionId = createSession.SessionId,
                                  PlaceId = createSession.PlaceId,
                                  CredentialType = createSession.CredentialType,
                                  LocalIdentifier = createSession.LocalIdentifier,
                                  ActualStart = createSession.ActualStart,
                                  CreateDate = createSession.CreateDate,
                                  EndedDate = endedSession.CreateDate,
                                  EndedSession = createSession.EndedSession,
                                  ActualEnd = endedSession.ActualEnd,
                                  AmountPaid = endedSession.AmountPaid,
                                  AmountDue = endedSession.AmountDue,
                                  AssumedExit = endedSession.AssumedExit,
                                  PaymentStatus = endedSession.PaymentStatus,
                                  MaasAppId = endedSession.MaasAppId,
                                  PaymentDate = endedSession.PaymentDate

                              }).ToListAsync();

            return data;
        }



        public async Task<MTParkingCustomer> UpdateMtParkingCustomerById(int id, bool automaticAccess)
        {
            var customer = await this._db.MTParkingCustomer.Where(x => x.MTParkingCustomerId == id).FirstOrDefaultAsync();
            if (customer != null)
            {
                customer.Enabled = automaticAccess;
                this._db.ChangeTracker.Entries<MTParkingCustomer>().ToList().ForEach(e => e.State = EntityState.Detached);
                this._db.MTParkingCustomer.Update(customer);
                await this._db.SaveChangesAsync();
            }
            return customer;
        }
    }
}
