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
    public  class BankColombiaValidateOtpBusiness: IBankColombiaValidateOtpBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaProductsUrlsSettings _bankColombiaProductsUrlsSettings;
        private readonly IMapper _mapper;

        public BankColombiaValidateOtpBusiness(BankColombiaProductsUrlsSettings bankColombiaProductsUrlsSettings,
                                               IBankColombiaAuthBusiness bankColombiaAuthBusiness, 
                                               IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                               IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope, IMapper mapper)
        {
            this._bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            this._bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            this._bankColombiaProductsUrlsSettings = bankColombiaProductsUrlsSettings;
            this._bankColombiaApiScope = bankColombiaApiScope.Value;
            this._mapper = mapper;
        }

        public async Task<BankCoValidateOtpResponseDto> ValidateOtpCodeAsync(ValidateOtpRequestDto model)
        {
            var urlRequest = this._bankColombiaProductsUrlsSettings.Url + this._bankColombiaProductsUrlsSettings.UrlValidateCode;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScope.ScopeProductManagement);
            var modelRequest = this._mapper.Map<BankCoValidateOtpRequestDto>(model);
            var content = JsonConvert.SerializeObject(modelRequest);
            var objValidateOtp = await this._bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoValidateOtpResponseDto>(urlRequest,
                                                                                                                                      objAuth.Access_Token, 
                                                                                                                                      content, 
                                                                                                                                      string.Empty, 
                                                                                                                                      model.ip,
                                                                                                                                      model.firmwareMobil);
            if (objValidateOtp == null)
                throw new Exception("El punto final de validacion codigo otp de bancolombia respondio nulo");

            return objValidateOtp;
        }
    }
}
