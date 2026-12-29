using AutoMapper;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Business.Interfaces.SecurityCodeController;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Business.Business.SecurityCodeController
{
    public class GenerateAndSendBusiness : IGenerateAndSendBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaSecurityCodeUrlsSettings _bankColombiaSecurityCodeUrlsSettings;
        private readonly IMapper _mapper;

        public GenerateAndSendBusiness(BankColombiaSecurityCodeUrlsSettings bankColombiaSecurityCodeUrlsSettings,
                                                        IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                        IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                                        IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                        IMapper mapper)
        {
            _bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            _bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            _bankColombiaApiScope = bankColombiaApiScope.Value;
            _bankColombiaSecurityCodeUrlsSettings = bankColombiaSecurityCodeUrlsSettings;
            _mapper = mapper;
        }

        public async Task<BankCoSecurityCodeGenerateAndSendResponse> GenerateAndSendAsync(SecurityCodeGenerateAndSendRequestDto model)
        {
            var urlRequest = _bankColombiaSecurityCodeUrlsSettings.Url + _bankColombiaSecurityCodeUrlsSettings.GenerateAndSend;

            var modelRequest = _mapper.Map<BankCoSecurityCodeGenerateAndSendRequest>(model);
            modelRequest.Data.TransactionId = ValidTransactionId(modelRequest.Data.TransactionId);
            var objAuth = await _bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(_bankColombiaApiScope.ScopeSecurityCodeGenerateAndSend);
            var content = JsonConvert.SerializeObject(modelRequest);
            var objPrepareTransaction = await _bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoSecurityCodeGenerateAndSendResponse>(urlRequest, 
                                                                                                                                                     objAuth.Access_Token, 
                                                                                                                                                     content, 
                                                                                                                                                     "securityCodeGenerateAndSend",
                                                                                                                                                     model.ip, 
                                                                                                                                                     model.firmwareMobil,
                                                                                                                                                     model.documentNumber);
            if (objPrepareTransaction == null)
                throw new Exception("El punto final del servicio generador del codigo OTP respondio nulo");

            if (objPrepareTransaction.Data != null)
                objPrepareTransaction.Data.TransactionId = modelRequest.Data.TransactionId ?? "";

            return objPrepareTransaction;
        }

        /// <summary>
        /// Se asegura que la propiedad TransactionId no sea nula
        /// </summary>
        /// <param name="modelRequest"></param>
        /// <returns></returns>
        private string ValidTransactionId(string transactionId)
        {
            return string.IsNullOrEmpty(transactionId) ? Guid.NewGuid().ToString().Replace("-","") : transactionId;
        }
    }
}
