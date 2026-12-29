using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System.CodeDom.Compiler;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Constants;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaCashOutBusiness : IBankColombiaCashOutBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaCashOutUrlsSettings _bankColombiaCashOutUrlsSettings;

        public BankColombiaCashOutBusiness(BankColombiaCashOutUrlsSettings bankColombiaCashOutUrlsSettings,
                                                        IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                        IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                                        IBankColombiaHttpRequestService bankColombiaHttpRequestService
                                                        )
        {
            this._bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            this._bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            this._bankColombiaApiScope = bankColombiaApiScope.Value;
            this._bankColombiaCashOutUrlsSettings = bankColombiaCashOutUrlsSettings;
        }

        public async Task<BankCoCOGenerateCodeResponseDto> CashOutBusinessAsync(BankCoCOGenerateCodeRequestDto modelRequest)
        {
            var urlRequest = this._bankColombiaCashOutUrlsSettings.Url + this._bankColombiaCashOutUrlsSettings.GenerateCode;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScope.ScopeCashOut);
            var content = JsonConvert.SerializeObject(modelRequest);
            var objPrepareTransaction = await this._bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoCOGenerateCodeResponseDto>(urlRequest, 
                                                                                                                                                objAuth.Access_Token, 
                                                                                                                                                content,
                                                                                                                                                "cashOutGenerateCode",
                                                                                                                                                modelRequest.ip, 
                                                                                                                                                modelRequest.firmwareMobile,
                                                                                                                                                modelRequest.documentNumber);
            if (objPrepareTransaction == null)
                throw new Exception("El punto final CashOut para preparar transaccion de bancolombia respondio nulo");

            return objPrepareTransaction;
        }

    }
}
