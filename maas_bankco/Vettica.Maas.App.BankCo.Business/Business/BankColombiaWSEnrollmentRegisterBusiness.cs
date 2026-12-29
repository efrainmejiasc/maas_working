using AutoMapper;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Common.Application;
using Vettica.Maas.App.BankCo.Constants;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Data.ContextDb;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaWSEnrollmentRegisterBusiness: IBankColombiaWSEnrollmentRegisterBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaWSWalletUrlsSettings _bankColombiaWSWalletUrlsSettings;
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly IOtpConfirmationRepository _otpConfirmationRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BankColombiaWSEnrollmentRegisterBusiness(IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                  IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                  IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                                  BankColombiaWSWalletUrlsSettings bankColombiaWSWalletUrlsSettings,
                                                  IBankCoUserWalletRepository bankCoUserWalletRepository,
                                                  IOtpConfirmationRepository otpConfirmationRepository,
                                                  IUnitOfWork unitOfWork,
                                                  IMapper mapper)
        {
            _bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            _bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            _bankColombiaWSWalletUrlsSettings = bankColombiaWSWalletUrlsSettings;
            _bankColombiaApiScope = bankColombiaApiScope.Value;
            _bankCoUserWalletRepository = bankCoUserWalletRepository;
            _otpConfirmationRepository = otpConfirmationRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        public async Task<BankCoWSEnrollmentRegisterResponseDto> WalletEnrollmentRegisterSyncAsync(WSEnrollmentRegisterRequestDto model)
        {
            var userBankco = await this._bankCoUserWalletRepository.GetBankCoUserWalletEnableByFirmwareMobilAsync(model.firmwareMobil, false);
            var urlRequest = this._bankColombiaWSWalletUrlsSettings.Url + this._bankColombiaWSWalletUrlsSettings.UrlEnrollmentRegister;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScope.ScopeWalletSync);
            var modelRequest = this._mapper.Map<BankCoWSEnrollmentRegisterRequestDto>(model);
            var content = JsonConvert.SerializeObject(modelRequest);
            var objEnrollmenRegister = await this._bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoWSEnrollmentRegisterResponseDto>(urlRequest, objAuth.Access_Token, content, "wsWalletEnrollmentRegister:" + userBankco.Key, model.ip, model.firmwareMobil);
            objEnrollmenRegister.data.customer ??= objEnrollmenRegister.data.customerResponse;
            if (objEnrollmenRegister == null)
                throw new Exception("El punto final enrollment register de sincronizacion bancolombia respondio nulo");

            if (objEnrollmenRegister.responseCode >= 200 && objEnrollmenRegister.responseCode <= 299)
            {
                if(objEnrollmenRegister.data.aditionalMessage == null)
                    objEnrollmenRegister.data.enabledTransaction = true;
                else
                    objEnrollmenRegister.data.enabledTransaction = objEnrollmenRegister.data.aditionalMessage.Contains(SingleConstants.AditionalMessage) ? false : true;

                var objUserWallet = SetBankCoUserWallet(model.firmwareMobil, objEnrollmenRegister.data.customer.relationship.relationshipId, model.data.security.enrollmentKey);
                var objDbUserWallet = await _bankCoUserWalletRepository.UpdateBankCoUserWalletAsync(objUserWallet, "enrollmentRegister");
                objEnrollmenRegister.data.confirmId = await CreateConfirmIdForPinPasswordRegistry(model);

                await _unitOfWork.SaveChangesAsync();
            }

            return objEnrollmenRegister;
        }

        private async Task<string> CreateConfirmIdForPinPasswordRegistry(WSEnrollmentRegisterRequestDto model)
        {
            var otpConfirmation = new OtpConfirmation()
            {
                Id = Guid.NewGuid().ToString(),
                FirmwareMobile = model.firmwareMobil,
                CreateDate = DateTime.UtcNow,
                ExpirationDate = DateTime.UtcNow.AddMinutes(5),
                Enable = true
            };
            _otpConfirmationRepository.Add(otpConfirmation);
            return otpConfirmation.Id;
        }

        private BankcoUserWallet SetBankCoUserWallet(string firmwareMobil, string relationShipId,string enrollmentKey)
        {
            var objBool = (!string.IsNullOrEmpty(relationShipId)) ? true : false;

            return HelperBankCoWalletUser.SetBankCoUserWallet(firmwareMobil,
                                                              string.Empty, //firstName
                                                              string.Empty, //firstSurname
                                                              string.Empty, //DocumentType
                                                              string.Empty, // DocumentNumber
                                                              DateTime.Now.Date, //birthDate
                                                              null, //issuedDate
                                                              string.Empty, //email
                                                              string.Empty, //emailNoPrivate
                                                              string.Empty, //mobilePhoneNumber
                                                              0, //version
                                                              enrollmentKey, //enrollmentKey,
                                                              string.Empty,//Key
                                                              relationShipId,//RelationShipId
                                                              true,//Syncronization
                                                              DateTime.Now, // CreateDate
                                                              objBool, //UserEnabled
                                                              string.Empty, //PinPassword,
                                                              string.Empty); //NumberMasked

        }
    }
}
