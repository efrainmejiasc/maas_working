using AutoMapper;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Diagnostics.Metrics;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaAccountsTransfersVoidBusiness : IBankColombiaAccountsTransfersVoidBusiness
    {

        private readonly IMapper _mapper;
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly IBankcoWalletPaymentRepository _bankCoWalletPaymentsRepository;
        private readonly BankColombiaWalletPaymentsUrlsSettings _bankColombiaWalletPaymentsUrlsSettings;

        public BankColombiaAccountsTransfersVoidBusiness(BankColombiaWalletPaymentsUrlsSettings bankColombiaWalletPaymentsUrlsSettings,
                                                     IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                     IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                                     IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                     IBankcoWalletPaymentRepository bankCoWalletPaymentsRepository,
                                                     IMapper mapper)
        {
            this._bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            this._bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            this._bankColombiaApiScope = bankColombiaApiScope.Value;
            this._bankCoWalletPaymentsRepository = bankCoWalletPaymentsRepository;
            this._bankColombiaWalletPaymentsUrlsSettings = bankColombiaWalletPaymentsUrlsSettings;
            this._mapper = mapper;
        }

        public async Task<BankCoAccountsTransfersVoidResponseDto> AccountsTransfersVoidBusinessAsync(AccountsTransfersVoidRequestDto model)
        {
            var update = true;
            var trackingIdLong = model.data.trackingId;
            var urlRequest = this._bankColombiaWalletPaymentsUrlsSettings.Url + this._bankColombiaWalletPaymentsUrlsSettings.UrlAccountsTransfersVoid;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScope.ScopeWalletPayments);
            var modelRequest = this._mapper.Map<BankCoAccountsTransfersVoidRequestDto>(model);

            modelRequest.data.trackingId = model.data.trackingId.Substring(model.data.trackingId.Length - 12);
            if(!model.data.transaction.originalTrackingId.Contains("#"))
                modelRequest.data.transaction.originalTrackingId = await this._bankCoWalletPaymentsRepository.GetOriginalTrackingId(model.firmwareMobil,model.data.identificationAccount.relationshipId,model.data.transaction.originalTrackingId);
            else
            {
                modelRequest.data.transaction.originalTrackingId = modelRequest.data.transaction.originalTrackingId.Split("#")[1];
                update = false;
            }


            var content = JsonConvert.SerializeObject(modelRequest);
            var objAccountsTransfers = await this._bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoAccountsTransfersVoidResponseDto>(urlRequest, 
                                                                                                                                                      objAuth.Access_Token, 
                                                                                                                                                      content, 
                                                                                                                                                      "accountsTransfersVoid", 
                                                                                                                                                      model.ip, 
                                                                                                                                                      model.firmwareMobil,
                                                                                                                                                      model.documentNumber);
            if (objAccountsTransfers == null)
                throw new Exception("El punto final de transferencias entre cuentas void bancolombia respondio nulo");

            var objWalletPayment = new BankcoWalletPayment();
            if (objAccountsTransfers.responseCode >= 200 && objAccountsTransfers.responseCode <= 299)
            {
                
                objWalletPayment = await this._bankCoWalletPaymentsRepository.UpdateBankCoWalletPaymentsCancelTransactionAsync(objAccountsTransfers.meta._messageId,
                                                                                                                               modelRequest.data.trackingId,
                                                                                                                               modelRequest.data.transaction.originalTrackingId,
                                                                                                                               objAccountsTransfers.responseCode.ToString(),
                                                                                                                               objAccountsTransfers.httpMessage, true);
            }
            else
            {
                objWalletPayment = await this._bankCoWalletPaymentsRepository.UpdateBankCoWalletPaymentsCancelTransactionAsync("BANCO RESPONDIO CON ERROR",
                                                                                                                               "BANCO RESPONDIO CON ERROR",
                                                                                                                               modelRequest.data.transaction.originalTrackingId,
                                                                                                                               objAccountsTransfers.responseCode.ToString(),
                                                                                                                               objAccountsTransfers.httpMessage, false);

            }
            return objAccountsTransfers;
        }

    }
}
