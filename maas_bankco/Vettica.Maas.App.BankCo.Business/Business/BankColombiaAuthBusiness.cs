using Microsoft.Extensions.Options;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Common.Application;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaAuthBusiness: IBankColombiaAuthBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankCoPaySessionTokenRepository _bankcoPaySessionTokenRepository;
        private readonly IBankColombiaAuthRequestService _bankColombiaAuthRequestService;
        public BankColombiaAuthBusiness(IBankColombiaAuthRequestService bankColombiaAuthRequestService,
                                        IBankCoPaySessionTokenRepository _bankcoPaySessionTokenRepository,
                                        IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope)
        {
            this._bankColombiaAuthRequestService = bankColombiaAuthRequestService;
            this._bankcoPaySessionTokenRepository = _bankcoPaySessionTokenRepository;
            this._bankColombiaApiScope = bankColombiaApiScope.Value;
        }

        public async Task<BankCoTokenResponseDto> GetAccessTokenAuthBankColombia(string scope)
        {
            var namePropertyScope = RetrieveScope.GetPropertyNameForValue(this._bankColombiaApiScope, scope);

            var tokenAlive = await this._bankcoPaySessionTokenRepository.GetTokenAliveAsync(namePropertyScope);

            if (!string.IsNullOrEmpty(tokenAlive))
            {
                var objAuthAlive = new BankCoTokenResponseDto()
                {
                    Access_Token = tokenAlive
                };
                return objAuthAlive;
            }

            var objAuth = await this._bankColombiaAuthRequestService.GetAccessTokenAuthBankColombia(scope);
            if (objAuth == null)
                throw new Exception("El punto final de autentificacion bancolombia respondio null " + scope);

            await this._bankcoPaySessionTokenRepository.UpdateBankcoPaySessionToken(namePropertyScope, objAuth.Access_Token);
            return objAuth;
        }
    }
}
