using AutoMapper;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Org.BouncyCastle.Security;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Business.Interfaces.SecurityCodeController;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Business.Business.SecurityCodeController
{
    public class ValidateBusiness : IValidateBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaSecurityCodeUrlsSettings _bankColombiaSecurityCodeUrlsSettings;
        private readonly IMapper _mapper;

        public ValidateBusiness(BankColombiaSecurityCodeUrlsSettings bankColombiaSecurityCodeUrlsSettings,
                                                        IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                        IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                                        IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                        IMapper mapper)
        {
            _bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            _bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            _bankColombiaApiScope = bankColombiaApiScope.Value;
            _bankColombiaSecurityCodeUrlsSettings = bankColombiaSecurityCodeUrlsSettings;
        }

        public async Task<BankCoSecurityCodeValidateResponse> ValidateAsync(SecurityCodeValidateRequestDto model)
        {
            var modelRequest = MapToCreateSecurityCodeValidateRequestDto(model);
            var urlRequest = _bankColombiaSecurityCodeUrlsSettings.Url + _bankColombiaSecurityCodeUrlsSettings.ValidateSecurityCode;
            var objAuth = await _bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(_bankColombiaApiScope.ScopeSecurityCodeValidate);
            var content = JsonConvert.SerializeObject(modelRequest);
            var objPrepareTransaction = await _bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoSecurityCodeValidateResponse>(urlRequest, 
                                                                                                                                              objAuth.Access_Token, 
                                                                                                                                              content, 
                                                                                                                                              "securityCodeValidate", 
                                                                                                                                              model.ip, 
                                                                                                                                              model.firmwareMobil,
                                                                                                                                              model.documentNumber);
            if (objPrepareTransaction == null)
                throw new Exception("El punto final del servicio validador del codigo OTP respondio nulo");

            return objPrepareTransaction;

        }


        public BankCoSecurityCodeValidateRequest MapToCreateSecurityCodeValidateRequestDto(SecurityCodeValidateRequestDto source)
        {
            var destino = new BankCoSecurityCodeValidateRequest()
            {
                Data = new BankCoSecurityCodeValidateRequestData
                {

                    TransactionId = source.Data.TransactionId,
                    SecurityCode = source.Data.SecurityCode,
                    Customer = new Customer
                    {
                        Identification = new Identification
                        {
                            RelationshipId = source.Data.Customer.Identification.RelationshipId
                        }
                    }

                }
            };
            return destino;
        }
    }
}
