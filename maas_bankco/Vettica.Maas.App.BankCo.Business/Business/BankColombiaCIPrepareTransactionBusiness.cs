using AutoMapper;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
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
    public class BankColombiaCIPrepareTransactionBusiness : IBankColombiaCIPrepareTransactionBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScopeSettings;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaCashInUrlsSettings _bankColombiaCashInUrlsSettings;
        private readonly IBankcoCashInRepository _bankCoCashInRepository;
        private readonly IMapper _mapper;

        public BankColombiaCIPrepareTransactionBusiness(IOptions<BankColombiaApiScopeSettings> bankColombiaApiScopeSettings,
                                                        IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                        BankColombiaCashInUrlsSettings bankColombiaCashInUrlsSettings,
                                                        IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                        IBankcoCashInRepository bankCoCashInRepository,
                                                        IMapper mapper)
        {
            this._bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            this._bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            this._bankColombiaApiScopeSettings = bankColombiaApiScopeSettings.Value;
            this._bankColombiaCashInUrlsSettings = bankColombiaCashInUrlsSettings;
            this._bankCoCashInRepository = bankCoCashInRepository;
            this._mapper = mapper;
        }

        public async Task<BankCoCIPrepareTransactionResponseDto> CIPrepareTransactionBusinessAsync(CIPrepareTransactionRequestDto model)
        {
            var urlRequest = this._bankColombiaCashInUrlsSettings.Url + this._bankColombiaCashInUrlsSettings.UrlPrepareTransaction;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScopeSettings.ScopeCashIn);
            var modelRequest = this._mapper.Map<BankCoCIPrepareTransactionRequestDto>(model);
            var content = JsonConvert.SerializeObject(modelRequest);
            var objPrepareTransaction = await this._bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoCIPrepareTransactionResponseDto>(urlRequest, 
                                                                                                                                                      objAuth.Access_Token, 
                                                                                                                                                      content, 
                                                                                                                                                      "ciPrepareTransaction", 
                                                                                                                                                      model.ip, 
                                                                                                                                                      model.firmwareMobil, 
                                                                                                                                                      model.documentNumber);
            if (objPrepareTransaction == null)
                throw new Exception("El punto final CashIn para prearar transaccion de bancolombia respondio nulo");

            if (objPrepareTransaction.responseCode >= 200 && objPrepareTransaction.responseCode <= 299)
            {
                var bankcoCashIn = SetBankcoCashIn(model, objPrepareTransaction);
                await this._bankCoCashInRepository.InsertBankcoCashInAsync(bankcoCashIn);
            }

            return objPrepareTransaction;
        }

        private BankcoCashIn SetBankcoCashIn(CIPrepareTransactionRequestDto request, BankCoCIPrepareTransactionResponseDto response)
        {
            var model = new BankcoCashIn()
            {
                FullName = request.data.operation.contactDetail.fullName,
                RelationShipId = request.data.operation.customer.identification.relationshipId,
                FirmwareMobile = request.firmwareMobil,
                PhoneNumber = request.data.operation.contactDetail.mobilePhoneNumber,
                Email = request.data.operation.contactDetail.email,
                ConfirmId = request.data.confirmId,
                CreateDate = DateTime.Now,
                PaymentType = request.data.operation.payment_method.type,
                PaymentUser = request.data.operation.payment_method.user_type,
                PaymentInstitutionCode = request.data.operation.payment_method.financial_institution_code,
                PaymentDescription = request.data.operation.payment_method.payment_description,
                Amount = Convert.ToDouble(request.data.operation.amount),
                IdentifierRecordPrepared = response.data.operation.identifierRecordPrepared,
                StatusTransaction = true,
                StatusDescription = response.data.operation.detailsOperationStatus,
                DateTimeRecord = response.data.operation.dateTimeRecord
            };

            return model;
        }
    }
}

