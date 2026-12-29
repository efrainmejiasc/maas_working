using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Vettica.Maas.App.BankCo.Business.Exceptions;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Common.Application;
using Vettica.Maas.App.BankCo.Common.Utilities;
using Vettica.Maas.App.BankCo.Constants;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Data.ContextDb;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Data.Repositories;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaTransfersBetweenAccountsBussiness : IBankColombiaTransfersBetweenAccountsBusiness
    {
        private readonly IMapper _mapper;
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly IBankcoWalletPaymentRepository _bankCoWalletPaymentsRepository;
        private readonly BankColombiaWalletPaymentsUrlsSettings _bankColombiaWalletPaymentsUrlsSettings;

        public BankColombiaTransfersBetweenAccountsBussiness(BankColombiaWalletPaymentsUrlsSettings bankColombiaWalletPaymentsUrlsSettings,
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

        public async Task<BankCoTransfersBetweenAccountsResponseDto> TransfersBetweenAccountsBusinessAsync(TransfersBetweenAccountsRequestDto model)
        {
            var trackingId = model.data.transaction.trackingId;
            var urlRequest = this._bankColombiaWalletPaymentsUrlsSettings.Url + this._bankColombiaWalletPaymentsUrlsSettings.UrlTransfersBetweenAccounts;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScope.ScopeWalletPayments);
            var modelRequest = this._mapper.Map<BankCoTransfersBetweenAccountsRequestDto>(model);
            var trackingIdBanco = EngineTools.CreateUniqueidentifier().ToString().Replace("-", "");
            trackingIdBanco = trackingIdBanco.Substring(trackingIdBanco.Length - 12);
            modelRequest.data.transaction.trackingId = trackingIdBanco;
            var content = JsonConvert.SerializeObject(modelRequest);
            var objTransferBetweenAccounts = await this._bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoTransfersBetweenAccountsResponseDto>(urlRequest, 
                                                                                                                                                               objAuth.Access_Token, 
                                                                                                                                                               content, 
                                                                                                                                                               "transferBetweenAccounts", 
                                                                                                                                                               model.ip, 
                                                                                                                                                               model.firmwareMobil, 
                                                                                                                                                               model.documentNumber);
            if (objTransferBetweenAccounts == null)
                throw new Exception("El punto final de transferencias entre cuentas bancolombia respondio nulo");

            
                var amount = model.data.transaction.amount.Replace(".00", "");
                var objWalletPayment = SetBankcoWalletPayment(model.firmwareMobil,
                                                              model.data.customer.identification.relationshipId,
                                                              model.data.thirdpartyDestinationAccount.account.type,
                                                              model.data.thirdpartyDestinationAccount.account.number,
                                                              Convert.ToDouble(amount),
                                                              trackingId,
                                                              objTransferBetweenAccounts.meta._messageId,
                                                              trackingIdBanco,
                                                              model.data.transaction.transactionDate,
                                                              objTransferBetweenAccounts.responseCode.ToString(),
                                                              objTransferBetweenAccounts.httpMessage);

                var objDbUserWallet = await this._bankCoWalletPaymentsRepository.InsertBankCoWalletPaymentsAsync(objWalletPayment);
            

            objTransferBetweenAccounts.trackingIdBanco = trackingIdBanco;
            return objTransferBetweenAccounts;
        }

        public async Task<BankCoTransfersBetweenAccountsResponseDto> TransmiTransfersBetweenAccountsBusinessAsync(TransfersBetweenAccountsRequestDto model)
        {
            var trackingId = model.data.transaction.trackingId;
            var urlRequest = this._bankColombiaWalletPaymentsUrlsSettings.Url + this._bankColombiaWalletPaymentsUrlsSettings.UrlTransfersBetweenAccounts;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScope.ScopeWalletPayments);
            var modelRequest = this._mapper.Map<BankCoTransfersBetweenAccountsRequestDto>(model);
            var trackingIdBanco = EngineTools.CreateUniqueidentifier().ToString().Replace("-", "");
            trackingIdBanco = trackingIdBanco.Substring(trackingIdBanco.Length - 12);
            modelRequest.data.transaction.trackingId = trackingIdBanco;
            var content = JsonConvert.SerializeObject(modelRequest);
            var objTransferBetweenAccounts = await this._bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoTransfersBetweenAccountsResponseDto>(urlRequest, objAuth.Access_Token, content, "transferBetweenAccounts", model.ip, model.firmwareMobil, model.documentNumber);

            if (objTransferBetweenAccounts == null)
            {
                throw new Exception("El punto final de transferencias entre cuentas bancolombia respondio nulo");
            }

            var amount = model.data.transaction.amount.Replace(".00", "");
            var objWalletPayment = TransmiSetBankcoWalletPayment(model.firmwareMobil,
                                                          model.data.customer.identification.relationshipId,
                                                          model.data.thirdpartyDestinationAccount.account.type,
                                                          model.data.thirdpartyDestinationAccount.account.number,
                                                          Convert.ToDouble(amount),
                                                          trackingId,
                                                          objTransferBetweenAccounts.meta._messageId,
                                                          trackingIdBanco,
                                                          model.data.transaction.transactionDate,
                                                          objTransferBetweenAccounts.responseCode.ToString(),
                                                          objTransferBetweenAccounts.httpMessage, model.concepto);

            var objDbUserWallet = await this._bankCoWalletPaymentsRepository.InsertBankCoWalletPaymentsAsync(objWalletPayment);


            objTransferBetweenAccounts.trackingIdBanco = trackingIdBanco;
            return objTransferBetweenAccounts;
        }

        private BankcoWalletPayment SetBankcoWalletPayment(string firmwareMobile, string relationShipId, string accountTypeDestination, string accountNumberDestination, double amount, string trackingId, string messageId, string trackingIdBanco, string transactionDate, string codeHttpResponse, string responseMessage)
        {
            return HelperBankCoWalletPayment.SetBankCoWalletPayment(firmwareMobile,
                                                                    Convert.ToDateTime(transactionDate),
                                                                    Convert.ToDateTime(transactionDate),
                                                                    relationShipId,
                                                                    accountTypeDestination,
                                                                    accountNumberDestination,
                                                                    amount,
                                                                    false,
                                                                    trackingId,
                                                                    "Recarga tarjeta tullave",
                                                                    messageId,
                                                                    trackingIdBanco,
                                                                    codeHttpResponse,
                                                                    responseMessage);
        }
        private BankcoWalletPayment TransmiSetBankcoWalletPayment(string firmwareMobile, string relationShipId, string accountTypeDestination, string accountNumberDestination, double amount, string trackingId, string messageId, string trackingIdBanco, string transactionDate, string codeHttpResponse, string responseMessage, string concepto)
        {
            return HelperBankCoWalletPayment.SetBankCoWalletPayment(firmwareMobile,
                                                                    Convert.ToDateTime(transactionDate),
                                                                    Convert.ToDateTime(transactionDate),
                                                                    relationShipId,
                                                                    accountTypeDestination,
                                                                    accountNumberDestination,
                                                                    amount,
                                                                    false,
                                                                    trackingId,
                                                                    concepto,
                                                                    messageId,
                                                                    trackingIdBanco,
                                                                    codeHttpResponse,
                                                                    responseMessage);
        }
    }
}