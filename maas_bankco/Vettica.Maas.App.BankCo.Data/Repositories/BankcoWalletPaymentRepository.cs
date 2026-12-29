using Microsoft.EntityFrameworkCore;
using Vettica.Maas.App.BankCo.Data.ContextDb;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Data.ModelsContext;

namespace Vettica.Maas.App.BankCo.Data.Repositories
{
    public class BankcoWalletPaymentRepository : IBankcoWalletPaymentRepository
    {
        private readonly ApplicationContext _applicationContext;
        public BankcoWalletPaymentRepository(ApplicationContext applicationContext)
        {
            this._applicationContext = applicationContext;
        }

        public async Task<BankcoWalletPayment> InsertBankCoWalletPaymentsAsync(BankcoWalletPayment model)
        {
            await this._applicationContext.AddAsync(model);
            await this._applicationContext.SaveChangesAsync();

            return model;
        }

        public async Task<List<BankcoWalletPayment>> GetBankCoWalletPaymentsByFirmwareMobilListAsync(string firmWareMobil, bool voidedTransaction)
        {
            return await this._applicationContext.BankcoWalletPayments
                        .Where(uw => uw.FirmwareMobile == firmWareMobil && uw.VoidedTransaction == voidedTransaction)
                        .OrderByDescending(uw => uw.CreateDate)
                        .Take(10)
                        .ToListAsync();
        }

        public async Task<List<BankcoWalletPayment>> GetBankCoWalletPaymentsByFirmwareMobilListAsync(string firmWareMobil, bool voidedTransaction,string relationShipId)
        {
            return await this._applicationContext.BankcoWalletPayments
                        .Where(uw => uw.FirmwareMobile == firmWareMobil && uw.VoidedTransaction == voidedTransaction && uw.RelationShipId == relationShipId)
                        .OrderByDescending(uw => uw.CreateDate)
                        .Take(10)
                        .ToListAsync();
        }

        public async Task<List<BankcoWalletPayment>> GetBankCoWalletPaymentsByRelationShipIdListAsync(bool voidedTransaction, string relationShipId)
        {
            //var colombiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");

            //var payments = await this._applicationContext.BankcoWalletPayments
            //    .Where(uw => uw.VoidedTransaction == voidedTransaction && uw.RelationShipId == relationShipId)
            //    .OrderByDescending(uw => uw.CreateDate)
            //    .Take(10)
            //    .Select(uw => new BankcoWalletPayment
            //    {
            //        IdWalletPayment = uw.IdWalletPayment,
            //        FirmwareMobile = uw.FirmwareMobile,
            //        CreateDate = TimeZoneInfo.ConvertTimeToUtc(uw.CreateDate, TimeZoneInfo.Local),
            //        CancelDate = TimeZoneInfo.ConvertTimeToUtc(uw.CancelDate, TimeZoneInfo.Local),
            //        VoidedTransaction = uw.VoidedTransaction,
            //        RelationShipId = uw.RelationShipId,
            //        AccountTypeDestination = uw.AccountTypeDestination,
            //        AccountNumberDestination = uw.AccountNumberDestination,
            //        Amount = uw.Amount,
            //        TrackingId = uw.TrackingId,
            //        DescriptionTransaction = uw.DescriptionTransaction,
            //        MessageId = uw.MessageId
            //    })
            //    .ToListAsync();

            var payments = await this._applicationContext.BankcoWalletPayments.
                                        Where(uw => uw.VoidedTransaction == voidedTransaction && uw.RelationShipId == relationShipId)
                                       .OrderByDescending(uw => uw.CreateDate)
                                       .Take(10).ToListAsync();

            return payments;
        }


        public async Task<BankcoWalletPayment> GetBankCoWalletPaymentsByFirmwareMobilAsync(string firmWareMobil, bool voidedTransaction)
        {
            return await this._applicationContext.BankcoWalletPayments
                        .Where(uw => uw.FirmwareMobile == firmWareMobil && uw.VoidedTransaction == voidedTransaction)
                        .OrderByDescending(uw => uw.CreateDate)
                        .FirstOrDefaultAsync();
        }

        public async Task<BankcoWalletPayment> GetBankCoWalletPaymentsByFirmwareMobilAsync(string firmWareMobil, bool voidedTransaction, string trackingId)
        {
            return await this._applicationContext.BankcoWalletPayments
                        .Where(uw => uw.FirmwareMobile == firmWareMobil && uw.VoidedTransaction == voidedTransaction && uw.TrackingId == trackingId)
                        .OrderByDescending(uw => uw.CreateDate)
                        .FirstOrDefaultAsync();
        }

        public async Task<BankcoWalletPayment> UpdateBankCoWalletPaymentsByFirmwareMobilAsync(BankcoWalletPayment model)
        {
            var objWalletPayment = await GetBankCoWalletPaymentsByFirmwareMobilAsync(model.FirmwareMobile, false);

            if (objWalletPayment != null)
            {
                objWalletPayment.CreateDate =  model.CreateDate;
                objWalletPayment.VoidedTransaction = true;
                objWalletPayment.RelationShipId = ! string.IsNullOrEmpty(model.RelationShipId) ? model.RelationShipId : objWalletPayment.RelationShipId;
                objWalletPayment.AccountTypeDestination = !string.IsNullOrEmpty(model.AccountTypeDestination) ? model.AccountTypeDestination : objWalletPayment.AccountTypeDestination;
                objWalletPayment.AccountNumberDestination = !string.IsNullOrEmpty(model.AccountNumberDestination) ? model.AccountNumberDestination : objWalletPayment.AccountNumberDestination;
                objWalletPayment.Amount = model.Amount > 0 ? model.Amount : objWalletPayment.Amount;
                objWalletPayment.TrackingId  = !string.IsNullOrEmpty(model.TrackingId) ? model.TrackingId : objWalletPayment.TrackingId;
                objWalletPayment.MessageId = !string.IsNullOrEmpty(model.MessageId) ? model.MessageId : objWalletPayment.MessageId;

                this._applicationContext.BankcoWalletPayments.Update(objWalletPayment);
                await this._applicationContext.SaveChangesAsync();

            }

            return model;
        }

        public async Task<BankcoWalletPayment> GetBankCoWalletPaymentsCancelTransaction(string trackingIdBankco)
        {
            var transaction = await this._applicationContext.BankcoWalletPayments
                                                                 .Where(x => x.TrackingIdBankco == trackingIdBankco)
                                                                 .OrderByDescending(uw => uw.CreateDate)
                                                                 .FirstOrDefaultAsync();
            return  transaction;
        }

        public async Task<BankcoWalletPayment> UpdateBankCoWalletPaymentsCancelTransactionAsync(string messageIdVoided,string trackingIdVoided, string trackingIdBankco, string codeResponse, string messageResponse, bool status)
        {
            var objWalletPayment = await GetBankCoWalletPaymentsCancelTransaction(trackingIdBankco);

            if (objWalletPayment != null)
            {
                objWalletPayment.VoidedTransaction = status;
                objWalletPayment.CancelDate = status? DateTime.Now: objWalletPayment.CancelDate;
                objWalletPayment.MessageIdVoided = messageIdVoided;
                objWalletPayment.TrackingIdVoided = trackingIdVoided;
                objWalletPayment.CodeHttpResponse = codeResponse;
                objWalletPayment.ResponseMessage = messageResponse;

                this._applicationContext.BankcoWalletPayments.Update(objWalletPayment);
                await this._applicationContext.SaveChangesAsync();

            }

            return objWalletPayment;
        }

        public async Task<string> GetOriginalTrackingId(string firmwareMobile, string relationShipId, string trackingId)
        {
            var trackingIdBankco = await this._applicationContext.BankcoWalletPayments
                                                                 .Where(x => x.FirmwareMobile == firmwareMobile
                                                                  && x.RelationShipId == relationShipId
                                                                  && !x.VoidedTransaction
                                                                  && x.TrackingId == trackingId)
                                                                 .OrderByDescending(uw => uw.CreateDate)
                                                                 .Select(x => x.TrackingIdBankco)
                                                                 .FirstOrDefaultAsync();
            return trackingIdBankco;
        }
    }
}
