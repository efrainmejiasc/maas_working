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
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaRSIRenewBusiness : IBankColombiaRSIRenewBusiness
    {
        private readonly IMapper _mapper;
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaRsiRenewUrlsSettings _bankColombiaRsiRenewUrlsSettings;


        public BankColombiaRSIRenewBusiness(IBankColombiaAuthBusiness bankColombiaAuthBusiness,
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

        public async Task<BankCoRSIRenewResponseDto> RSIRenewBusinessAsync(RSIRenewRequestDto model)
        {
            var urlRequest = this._bankColombiaRsiRenewUrlsSettings.Url + this._bankColombiaRsiRenewUrlsSettings.UrlRsiRenew;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScope.ScopeRsiRenew);
            var modelRequest = this._mapper.Map<BankCoRSIRenewRequestDto>(model);
            var content = JsonConvert.SerializeObject(modelRequest);
            var objRsiRenew = await this._bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoRSIRenewResponseDto>(urlRequest, 
                                                                                                                                objAuth.Access_Token, 
                                                                                                                                content, 
                                                                                                                                "rsiRenew", 
                                                                                                                                model.ip, 
                                                                                                                                model.firmWareMobile, 
                                                                                                                                model.identificationNumber);
            if (objRsiRenew == null)
                throw new Exception("El punto final de renovacion relationShipId de bancolombia respondio nulo");

            if (objRsiRenew.responseCode >= 200 && objRsiRenew.responseCode <= 299)
                await this._bankCoUserWalletRepository.UserRenewRsi(model.identificationNumber, objRsiRenew.data.customer.relationship.relationshipId);

            return objRsiRenew;
        }
    }
}
