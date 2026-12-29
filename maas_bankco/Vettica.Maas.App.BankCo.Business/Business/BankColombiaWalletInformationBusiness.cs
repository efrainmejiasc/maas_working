using AutoMapper;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaWalletInformationBusiness : IBankColombiaWalletInformationBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaWalletInformationUrlsSettings _bankColombiaWalletInformationUrlsSettings;
        private readonly IMapper _mapper;

        public BankColombiaWalletInformationBusiness(IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                     IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                     IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                                     BankColombiaWalletInformationUrlsSettings bankColombiaWalletInformationUrlsSettings, 
                                                     IMapper mapper)
        {
            this._bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            this._bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            this._bankColombiaWalletInformationUrlsSettings = bankColombiaWalletInformationUrlsSettings;
            this._bankColombiaApiScope = bankColombiaApiScope.Value;
            this._mapper = mapper;
        }

        public async Task<BankCoWalletInformationResponseDto> WalletInformationBalanceAsync(WalletInformationRequestDto model)
        {
            var urlRequest = this._bankColombiaWalletInformationUrlsSettings.Url + this._bankColombiaWalletInformationUrlsSettings.UrlRetrieveBalance;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScope.ScopeWalletInformation);
            var modelRequest = this._mapper.Map<BankCoWalletInformationRequestDto>(model);
            var content = JsonConvert.SerializeObject(modelRequest);
            var objRetrieveBalance = await this._bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoWalletInformationResponseDto>(urlRequest, 
                                                                                                                                               objAuth.Access_Token, 
                                                                                                                                               content,
                                                                                                                                               "retrieveBalanceWallet", 
                                                                                                                                               model.ip, 
                                                                                                                                               model.firmwareMobil, 
                                                                                                                                               model.documentNumber);
            if (objRetrieveBalance == null)
                throw new Exception("El punto final de devolver el balance de la billetera de bancolombia respondio nulo");

            return objRetrieveBalance;
        }
    }
}
