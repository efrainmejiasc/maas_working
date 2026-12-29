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
    public class BankColombiaCIRetrieveStatusBusiness: IBankColombiaCIRetrieveStatusBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScopeSettings;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaCashInUrlsSettings _bankColombiaCashInUrlsSettings;
        private readonly IMapper _mapper;
        public BankColombiaCIRetrieveStatusBusiness(IOptions<BankColombiaApiScopeSettings> bankColombiaApiScopeSettings,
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

        public async Task<BankCoCIRetrieveStatusTransactionResponseDto> CIRetrieveStatusTransactionBusinessAsync(CIRetrieveStatusTransactionRequestDto model)
        {
            var urlRequest = this._bankColombiaCashInUrlsSettings.Url + this._bankColombiaCashInUrlsSettings.UrlRetrieveStatus;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScopeSettings.ScopeCashIn);
            var modelRequest = this._mapper.Map<BankCoCIRetrieveStatusTransactionRequestDto>(model);
            var content = JsonConvert.SerializeObject(modelRequest);
            var objCIRetrieveStatus = await this._bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoCIRetrieveStatusTransactionResponseDto>(urlRequest, 
                                                                                                                                                           objAuth.Access_Token, 
                                                                                                                                                           content, 
                                                                                                                                                           string.Empty, 
                                                                                                                                                           model.ip, 
                                                                                                                                                           model.firmwareMobil,
                                                                                                                                                           model.documentNumber);
            if (objCIRetrieveStatus == null)
                throw new Exception("El punto final para obtener status de transaccion cashIn de bancolombia respondio nulo");

            return objCIRetrieveStatus;
        }
    }
}
