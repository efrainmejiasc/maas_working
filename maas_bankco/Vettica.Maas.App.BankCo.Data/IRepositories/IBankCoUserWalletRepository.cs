using Vettica.Maas.App.BankCo.Data.IRepositories.Base;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Data.Repositories.Base;

namespace Vettica.Maas.App.BankCo.Data.IRepositories
{
    public interface IBankCoUserWalletRepository : ICrudRepositoryAsync<BankcoUserWallet, int>, IRepository
    {
        void Update(BankcoUserWallet user);
        Task<bool> ExistsFirwareMobile(string firmwareMobile);
        Task<BankcoUserWallet> DeleteUserBankcoWallet(string documentNumber);
        Task<bool> UserRenewRsi(string identification, string relationShipId);
        Task<BankcoUserWallet> UpdateBankCoUserWalletAsync(BankcoUserWallet model, string fromMethod);
        Task<BankcoUserWallet> InsertBankCoUserWalletAsync(BankcoUserWallet model);
        Task<List<BankcoUserWallet>> DisableUserBankcoWallet(string firmwareMobile);
        Task<List<BankcoUserWallet>> DeleteUserLogic(string firmwareMobile, string phoneNumber);
        Task<bool> ExistsUser(string identification, CancellationToken cancellationToken = default);
        Task<bool> ExistsUser(string identification, bool userEnabled, CancellationToken cancellationToken = default);
        Task<BankcoUserWallet> GetBankCoUserWalletByDocumentAsync(string documentNumber, CancellationToken cancellationToken = default);
        Task<BankcoUserWallet> GetBankCoUserWalletByDocumentAsync(string documentNumber, bool userEnabled, CancellationToken cancellationToken = default);
        Task<BankcoUserWallet> GetBankCoUserWalletByFirmwareMobilAsync(string firmWareMobil, CancellationToken cancellationToken = default);
        Task<List<BankcoUserWallet>> GetBankCoUserWalletListByFirmwareMobilAsync(string firmWareMobil, CancellationToken cancellationToken = default);
        Task<BankcoUserWallet> GetBankCoUserWalletByFirmwareMobilAsync(string firmWareMobil, bool userEnabled, CancellationToken cancellationToken = default);
        Task<BankcoUserWallet> GetBankCoUserWalletEnableByEmailAsync(string email, bool userEnabled, CancellationToken cancellationToken = default);
        Task<BankcoUserWallet> GetBankCoUserWalletEnableByFirmwareMobilAsync(string firmWareMobil, bool userEnabled, CancellationToken cancellationToken = default);
        Task<BankcoUserWallet> GetBankCoUserWalletByRelationShipIdAsync(string relationShipId, bool userEnabled, CancellationToken cancellationToken = default);
        Task<List<BankcoUserWallet>> GetBankCoUserWalletListByFirmwareMobilAsync(string firmWareMobil, bool userEnabled, CancellationToken cancellationToken = default);
        Task<List<BankcoUserWallet>> GetBankCoUserWalletListByFirmwareMobilAsync(string firmWareMobil, string phoneNumber, CancellationToken cancellationToken = default);
        Task<BankcoUserWallet> GetBankCoUserWalletByDocumentAsync(string documentType, string documentNumber, CancellationToken cancellationToken = default);
        Task<BankcoUserWallet> GetBankCoUserWalletByFirmwareMobilAsync(string firmWareMobil, bool userEnabled, string enrollmentKey, CancellationToken cancellationToken = default);
        Task<BankcoUserWallet> GetBankCoUserWalletEnableByCognitoUserIdAsync(Guid cognitoUserId, bool userEnabled, CancellationToken cancellationToken = default);
     }
}
