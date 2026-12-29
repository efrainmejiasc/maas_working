using AutoMapper;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Data.ContextDb;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Data.Repositories;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaRSIAuthBusiness : IBankColombiaRSIAuthBusiness
    { 
        private readonly IMapper _mapper;
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaRsiRenewUrlsSettings _bankColombiaRsiRenewUrlsSettings;


        public  BankColombiaRSIAuthBusiness(IBankColombiaAuthBusiness bankColombiaAuthBusiness, 
                                            IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                            IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                            BankColombiaRsiRenewUrlsSettings bankColombiaRsiRenewUrlsSettings,
                                            IBankCoUserWalletRepository bankCoUserWalletRepository,
                                            IMapper mapper)
        {
            this._bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            this._bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            this._bankColombiaApiScope = bankColombiaApiScope.Value;
            this._bankCoUserWalletRepository = bankCoUserWalletRepository;
            this._bankColombiaRsiRenewUrlsSettings = bankColombiaRsiRenewUrlsSettings;
            this._mapper = mapper;
        }

        public async Task<BankCoRSIAuthResponseDto> RSIAuthenticationBusinessAsync(RSIAuthRequestDto model)
        {
            var objRsiAuth = new BankCoRSIAuthResponseDto();
            var exitsIdentificationNumber =  await this._bankCoUserWalletRepository.ExistsUser(model.data.customer.identification.number,true);
            if (!exitsIdentificationNumber)
            {
                objRsiAuth.responseCode = 404;
                objRsiAuth.httpCode = "404";
                objRsiAuth.moreInformation = "No existe en BankcoUserWallet el numero de identificacion: " + model.data.customer.identification.number;
                return objRsiAuth;
            }

            var urlRequest = this._bankColombiaRsiRenewUrlsSettings.Url + this._bankColombiaRsiRenewUrlsSettings.UrlRsiAuthentication;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScope.ScopeRsiRenew);
            var modelRequest = this._mapper.Map<BankCoRSIAuthRequestDto>(model);
            var content = JsonConvert.SerializeObject(modelRequest);
            objRsiAuth = await this._bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoRSIAuthResponseDto>(urlRequest, 
                                                                                                                          objAuth.Access_Token, 
                                                                                                                          content, 
                                                                                                                          "rsiAuthentication",
                                                                                                                          model.ip, 
                                                                                                                          model.firmWareMobile,
                                                                                                                          modelRequest.data.customer.identification.number);
            if (objRsiAuth == null)
                throw new Exception("El punto final de autentificacion cliente relationShipId de bancolombia respondio nulo");

            objRsiAuth.identificationNumber = model.data.customer.identification.number;
            return objRsiAuth;
        }
    }
}
