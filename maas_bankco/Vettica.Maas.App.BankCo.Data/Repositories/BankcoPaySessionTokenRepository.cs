using Microsoft.EntityFrameworkCore;
using Vettica.Maas.App.BankCo.Data.ContextDb;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Data.ModelsContext;

namespace Vettica.Maas.App.BankCo.Data.Repositories
{
    public class BankCoPaySessionTokenRepository : IBankCoPaySessionTokenRepository
    {
        private readonly ApplicationContext _applicationContext;
        public BankCoPaySessionTokenRepository(ApplicationContext applicationContext)
        {
            this._applicationContext = applicationContext;
        }

        public async Task<string> GetTokenAliveAsync(string scope)
        {
            var objSessionToken = await GetBankcoPaySessionTokenAliveAsync(scope);
            return objSessionToken != null ? objSessionToken.Token : string.Empty;
        }


        public async Task<BankcoPaySessionToken> GetBankcoPaySessionTokenAliveAsync(string scope)
        {
            DateTime fiveMinutsValidate = DateTime.UtcNow.AddMinutes(-5);

            var objSessionToken = await this._applicationContext.BankcoPaySessionToken
                                 .Where(x => x.CreateDate >= fiveMinutsValidate && x.Scope == scope).FirstOrDefaultAsync();

            return objSessionToken;
        }

        public async Task<BankcoPaySessionToken> UpdateBankcoPaySessionToken(string scope, string token)
        {
            var objSessionToken = await this._applicationContext.BankcoPaySessionToken
                                 .Where(x => x.Scope == scope).OrderByDescending(x => x.CreateDate) 
                                 .FirstOrDefaultAsync();

            if (objSessionToken != null)
            {
                objSessionToken.Token = token;
                objSessionToken.CreateDate = DateTime.UtcNow;

                this._applicationContext.BankcoPaySessionToken.Update(objSessionToken);
                await  this._applicationContext.SaveChangesAsync();
            }

            return objSessionToken;
        }
    }
}
