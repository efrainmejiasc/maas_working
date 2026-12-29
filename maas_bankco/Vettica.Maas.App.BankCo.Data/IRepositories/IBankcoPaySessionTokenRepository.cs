using Vettica.Maas.App.BankCo.Data.IRepositories.Base;
using Vettica.Maas.App.BankCo.Data.ModelsContext;

namespace Vettica.Maas.App.BankCo.Data.IRepositories
{
    public interface IBankCoPaySessionTokenRepository : IRepository
    {
        Task<string> GetTokenAliveAsync(string scope);
        Task<BankcoPaySessionToken> GetBankcoPaySessionTokenAliveAsync(string scope);
        Task<BankcoPaySessionToken> UpdateBankcoPaySessionToken(string scope, string token);
    }
}
