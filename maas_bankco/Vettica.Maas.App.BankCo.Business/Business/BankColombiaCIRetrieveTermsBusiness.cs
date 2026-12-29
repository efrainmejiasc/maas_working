using AutoMapper;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaCIRetrieveTermsBusiness : IBankColombiaCIRetrieveTermsBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScopeSettings;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaCashInUrlsSettings _bankColombiaCashInUrlsSettings;
        private readonly IMapper _mapper;
        public BankColombiaCIRetrieveTermsBusiness(IOptions<BankColombiaApiScopeSettings> bankColombiaApiScopeSettings,
                                                   IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                   IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                   BankColombiaCashInUrlsSettings bankColombiaCashInUrlsSettings,
                                                   IMapper mapper)
        {
            this._bankColombiaApiScopeSettings = bankColombiaApiScopeSettings.Value;
            this._bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            this._bankColombiaCashInUrlsSettings = bankColombiaCashInUrlsSettings;
            this._bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            this._mapper = mapper;
        }

        public async Task<BankCoCIRetrieveTermsResponseDto> CIRetrieveTermsBusinessAsync(CIRetrieveTermsRequestDto model)
        {
            var urlRequest = this._bankColombiaCashInUrlsSettings.Url + this._bankColombiaCashInUrlsSettings.UrlRetrieveTerms;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScopeSettings.ScopeCashIn);
            var modelRequest = this._mapper.Map<BankCoCIRetrieveTermsRequestDto>(model);
            var content = JsonConvert.SerializeObject(modelRequest);
            var objCIRetrieveTerms = await this._bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoCIRetrieveTermsResponseDto>(urlRequest, 
                                                                                                                                              objAuth.Access_Token, 
                                                                                                                                              content,
                                                                                                                                              "ciTermsPse", 
                                                                                                                                              model.ip, 
                                                                                                                                              model.firmwareMobil, 
                                                                                                                                              model.documentNumber);
            if (objCIRetrieveTerms == null)
                throw new Exception("El punto final para obtener terminos cashIn de bancolombia respondio nulo");

            return objCIRetrieveTerms;
        }
    }
}
