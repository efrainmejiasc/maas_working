using AutoMapper;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Vettica.Maas.App.BankCo.Business.Exceptions;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Common.Application;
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
    public class BankColombiaAcceptTermsBusiness : IBankColombiaAcceptTermsBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaProductsUrlsSettings _bankColombiaProductsUrlsSettings;
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly IUserMaasAppRepository _userMaasAppRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;


        public BankColombiaAcceptTermsBusiness(BankColombiaProductsUrlsSettings bankColombiaProductsUrlsSettings,
                                               IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                               IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                               IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                               IBankCoUserWalletRepository bankCoUserWalletRepository,
                                               IUserMaasAppRepository userMaasAppRepository,
                                               IUnitOfWork unitOfWork,
                                               IMapper mapper)
        {
            _bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            _bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            _bankColombiaApiScope = bankColombiaApiScope.Value;
            _bankColombiaProductsUrlsSettings = bankColombiaProductsUrlsSettings;
            _bankCoUserWalletRepository = bankCoUserWalletRepository;
            _userMaasAppRepository = userMaasAppRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<BankCoAcceptTermsResponseDto> AcceptTermsConditionsBusinessAsync(AcceptTermsRequestDto model)
        {
            var userBankco = await _bankCoUserWalletRepository.GetBankCoUserWalletEnableByFirmwareMobilAsync(model.firmwareMobil, false);

            var identificationNumber = string.Empty;
            if (userBankco != null)
                identificationNumber = !string.IsNullOrEmpty(userBankco.DocumentNumber) ? userBankco.DocumentNumber : string.Empty;

            var users = await _userMaasAppRepository.UpdateUserMaasApp(model.firmwareMobil, model.data.customer.contactDetail.mobilePhoneNumber, model.data.customer.personalData.firstName, model.data.customer.personalData.firstSurname, identificationNumber);
            if (users.Count == 0)
            {
                var objCustomerMassAppNotExist = new BankCoAcceptTermsResponseDto();
                objCustomerMassAppNotExist.responseCode = 404;
                objCustomerMassAppNotExist.httpMessage = "No existe en UserMaasApp el usuario Activo de Firmware: " + model.firmwareMobil;
                return objCustomerMassAppNotExist;
            }

            var urlRequest = _bankColombiaProductsUrlsSettings.Url + _bankColombiaProductsUrlsSettings.UrlAcceptTerms;
            var objAuth = await _bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(_bankColombiaApiScope.ScopeProductManagement);
            var modelRequest = _mapper.Map<BankCoAcceptTermsRequestDto>(model);
            modelRequest.data.termsCondition.thirdPartyClauses = new ThirdPartyClausesTermsRequest();
            modelRequest.data.termsCondition.thirdPartyClauses.acceptanceDate = DateTime.Now.Date.ToString("yyyy-MM-dd"); // Buscar en bankCoUserWallet por cognito
            var email = modelRequest.data.customer.contactDetail.email;

            if (string.IsNullOrEmpty(model.emailNoPrivate) && (email.EndsWith("@privaterelay.appleid.com") || email.EndsWith("@icloud.com")))
                throw new BusinessException("Se debe solicitar un correo electrónico no privado");

            if (!string.IsNullOrEmpty(model.emailNoPrivate) && (model.emailNoPrivate.EndsWith("@privaterelay.appleid.com") || model.emailNoPrivate.EndsWith("@icloud.com")))
                throw new BusinessException("Se debe ingresar un correo electrónico no privado");

            if (!string.IsNullOrEmpty(model.emailNoPrivate) && (email.EndsWith("@privaterelay.appleid.com") || email.EndsWith("@icloud.com")))
                modelRequest.data.customer.contactDetail.email = model.emailNoPrivate;

            var content = JsonConvert.SerializeObject(modelRequest);
            var objAcceptTerms = await _bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoAcceptTermsResponseDto>(urlRequest, objAuth.Access_Token, content, string.Empty, model.ip, model.firmwareMobil);
            if (objAcceptTerms == null)
                throw new Exception("El punto final de aceptar terminos y condiciones de bancolombia respondio nulo");

            if (objAcceptTerms.responseCode >= 200 && objAcceptTerms.responseCode <= 299)
            {
                var objUserWallet = SetBankCoUserWallet(model, objAcceptTerms.data.security.enrollmentKey);
                var objDbUserWallet = await _bankCoUserWalletRepository.UpdateBankCoUserWalletAsync(objUserWallet, "acceptTermsConditions");

                var userMaasApp = SetUserMaasApp(model, objUserWallet.DocumentNumber);
                await _userMaasAppRepository.UpdateUserMaasApp(userMaasApp);
                await _unitOfWork.SaveChangesAsync();
            }

            return objAcceptTerms;
        }


        private BankcoUserWallet SetBankCoUserWallet(AcceptTermsRequestDto x, string enrollmentKey)
        {
            return HelperBankCoWalletUser.SetBankCoUserWallet(x.firmwareMobil,
                                                              x.data.customer.personalData.firstName,
                                                              x.data.customer.personalData.firstSurname,
                                                              string.Empty, //DocumentType 
                                                              string.Empty,//DocumentNumber
                                                              Convert.ToDateTime(x.data.customer.personalData.birthDate),
                                                              null,//issuedDate
                                                              x.data.customer.contactDetail.email,
                                                              x.emailNoPrivate,
                                                              x.data.customer.contactDetail.mobilePhoneNumber,
                                                              Convert.ToInt32(x.data.termsCondition.productTerms.version),
                                                              enrollmentKey,
                                                              string.Empty,//Key
                                                              string.Empty,//RelationShipId
                                                              false,//Syncronization
                                                              DateTime.Now,// CreateDate
                                                              false,//UserEnabled
                                                              string.Empty, string.Empty, //PinPassword, NumberMasked
                                                              DateTime.Now); // TyCAceptanceDate

        }

        private UserMaasApp SetUserMaasApp(AcceptTermsRequestDto x, string documentNumber)
        {
            var userMaasApp = new UserMaasApp()
            {
                FirmwareMobile = x.firmwareMobil,
                FirstName = x.data.customer.personalData.firstName,
                FirstLastName = x.data.customer.personalData.firstSurname,
                Email = x.data.customer.contactDetail.email,
                PhoneNumber = x.data.customer.contactDetail.mobilePhoneNumber,
                Identification = documentNumber
            };

            return userMaasApp;
        }
    }
}
