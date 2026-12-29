using AutoMapper;
using Microsoft.Extensions.Options;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaFinancialInstitutionBusiness : IBankColombiaFinancialInstitutionBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly BankColombiaFinancialInstitutionsUrlsSettings _bankColombiaFinancialInstitutionsUrlsSettings;
        private readonly IMapper _mapper;

        public BankColombiaFinancialInstitutionBusiness(IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                  IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                  IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                                  IBankCoUserWalletRepository bankCoUserWalletRepository,
                                                  BankColombiaFinancialInstitutionsUrlsSettings bankColombiaFinancialInstitutionsUrlsSettings,
                                                  IMapper mapper)
        {
            this._bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            this._bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            this._bankColombiaApiScope = bankColombiaApiScope.Value;
            this._bankCoUserWalletRepository = bankCoUserWalletRepository;
            this._bankColombiaFinancialInstitutionsUrlsSettings = bankColombiaFinancialInstitutionsUrlsSettings;
            this._mapper = mapper;
        }

        public async Task<BankCoFinancialInstitutionsResponseDto> RetrieveFinancialInstitutionsAsync(string firmwareMobil, string ip)
        {
            var urlRequest = this._bankColombiaFinancialInstitutionsUrlsSettings.Url + this._bankColombiaFinancialInstitutionsUrlsSettings.UrlFinancialInstitutions;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScope.ScopeFinancialInstitutions);
            var objFinancialInstitutions = await this._bankColombiaHttpRequestService.GetBankColombiaApiResponseWithHeaders<BankCoFinancialInstitutionsResponseDto>(urlRequest, objAuth.Access_Token,"retrieveFinancialInstitutions", ip, firmwareMobil);
            if (objFinancialInstitutions == null)
                throw new Exception("El punto final de obtener instituciones financieras de bancolombia respondio nulo");

            return objFinancialInstitutions;
        }

    }
}
