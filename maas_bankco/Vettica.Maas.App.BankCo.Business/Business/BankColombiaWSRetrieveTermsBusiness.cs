using Microsoft.Extensions.Options;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaWSRetrieveTermsBusiness : IBankColombiaWSRetrieveTermsBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaWSTermsUrlsSettings _bankColombiaWSTermsUrlsSettings;

        public BankColombiaWSRetrieveTermsBusiness(IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                      IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                      IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                                      BankColombiaWSTermsUrlsSettings bankColombiaWSTermsUrlsSettings)
        {
            this._bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            this._bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            this._bankColombiaWSTermsUrlsSettings = bankColombiaWSTermsUrlsSettings;
            this._bankColombiaApiScope = bankColombiaApiScope.Value;
        }

        public async Task<BankCoWSRetrieveTermsResponseDto> RetrieveTermsSyncAsync(string firmwareMobil)
        {
            var urlRequest = this._bankColombiaWSTermsUrlsSettings.Url + this._bankColombiaWSTermsUrlsSettings.UrlRetrieveTerms;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScope.ScopeWalletSyncRetrieveTerms);
            var objRetrieveTerms = await this._bankColombiaHttpRequestService.GetBankColombiaApiResponseWithHeaders<BankCoWSRetrieveTermsResponseDto>(urlRequest, objAuth.Access_Token, string.Empty, string.Empty, firmwareMobil);
            if (objRetrieveTerms == null)
                throw new Exception("El punto final de obtener terminos de sincronizacion bancolombia respondio nulo");

            return objRetrieveTerms;
        }

    }
}
