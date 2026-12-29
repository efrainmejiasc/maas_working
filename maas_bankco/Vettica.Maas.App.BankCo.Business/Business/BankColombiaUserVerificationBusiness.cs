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
    public class BankColombiaUserVerificationBusiness: IBankColombiaUserVerificationBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaWSCustomerUrlsSettings _bankColombiaWSCustomerUrlsSettings;
        private readonly IMapper _mapper;

        public BankColombiaUserVerificationBusiness(IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                      IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                      IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                                      BankColombiaWSCustomerUrlsSettings bankColombiaWSCustomerUrlsSettings, IMapper mapper)
        {
            this._bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            this._bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            this._bankColombiaWSCustomerUrlsSettings = bankColombiaWSCustomerUrlsSettings;
            this._bankColombiaApiScope = bankColombiaApiScope.Value;
            this._mapper = mapper;
        }

        public async Task<BankCoStrResponseDto> UserVerificationAsync(WSCustomerVerificationRequestDto model)
        {
            var urlRequest = this._bankColombiaWSCustomerUrlsSettings.Url + this._bankColombiaWSCustomerUrlsSettings.UrlValidateCustomer;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScope.ScopeWalletSyncCustomer);
            var modelRequest = this._mapper.Map<BankCoWSCustomerValidateRequestDto>(model);
            var content = JsonConvert.SerializeObject(modelRequest);
            var objCustomerValidate = await this._bankColombiaHttpRequestService.PostBankColombiaApply<BankCoStrResponseDto>(urlRequest, 
                                                                                                                             objAuth.Access_Token, 
                                                                                                                             content, "validateCustomerSync", 
                                                                                                                             model.ip, 
                                                                                                                             model.firmwareMobil,
                                                                                                                             model.data.customer.identification.number);
            if (objCustomerValidate == null)
                throw new Exception("El punto final de verificacion cliente  de bancolombia respondio nulo");

            return objCustomerValidate;
        }
    }
}
