using Vettica.Maas.App.BankCo.Data.IRepositories.Base;
using Vettica.Maas.App.BankCo.Data.ModelsContext;

namespace Vettica.Maas.App.BankCo.Data.IRepositories
{
    public interface IBankcoWalletPaymentRepository : IRepository
    {
        Task<BankcoWalletPayment> InsertBankCoWalletPaymentsAsync(BankcoWalletPayment model);
        Task<BankcoWalletPayment> GetBankCoWalletPaymentsCancelTransaction(string trackingIdBankco);
        Task<string> GetOriginalTrackingId(string firmwareMobile, string relationShipId, string trackingId);
        Task<BankcoWalletPayment> UpdateBankCoWalletPaymentsCancelTransactionAsync(string messageIdVoided, string trackingIdVoided, string trackingIdBankco, string codeResponse, string messageResponse, bool status);

        Task<BankcoWalletPayment> UpdateBankCoWalletPaymentsByFirmwareMobilAsync(BankcoWalletPayment model);
        Task<BankcoWalletPayment> GetBankCoWalletPaymentsByFirmwareMobilAsync(string firmWareMobil, bool voidedTransaction);
        Task<List<BankcoWalletPayment>> GetBankCoWalletPaymentsByFirmwareMobilListAsync(string firmWareMobil, bool voidedTransaction);
        Task<List<BankcoWalletPayment>> GetBankCoWalletPaymentsByRelationShipIdListAsync(bool voidedTransaction, string relationShipId);
        Task<BankcoWalletPayment> GetBankCoWalletPaymentsByFirmwareMobilAsync(string firmWareMobil, bool voidedTransaction, string trackingId);
        Task<List<BankcoWalletPayment>> GetBankCoWalletPaymentsByFirmwareMobilListAsync(string firmWareMobil, bool voidedTransaction, string relationShipId);
    }
}
