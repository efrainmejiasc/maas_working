using AutoMapper;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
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
    public class BankColombiaWSRegisterTermsBusiness: IBankColombiaWSRegisterTermsBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaWSTermsUrlsSettings _bankColombiaWSTermsUrlsSettings;
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BankColombiaWSRegisterTermsBusiness(IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                   IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                   IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                                   BankColombiaWSTermsUrlsSettings bankColombiaWSTermsUrlsSettings,
                                                   IBankCoUserWalletRepository bankCoUserWalletRepository,
                                                   IUnitOfWork unitOfWork,
                                                   IMapper mapper)
        {
            _bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            _bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            _bankColombiaWSTermsUrlsSettings = bankColombiaWSTermsUrlsSettings;
            _bankColombiaApiScope = bankColombiaApiScope.Value;
            _bankCoUserWalletRepository = bankCoUserWalletRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BankCoWSRegisterTermsResponseDto> RegisterTermsSyncAsync(WSRegisterTermsRequestDto model)
        {
            var userBankco = await _bankCoUserWalletRepository.GetBankCoUserWalletEnableByFirmwareMobilAsync(model.firmwareMobil, false);
            if (userBankco == null)
                throw new Exception("No se encontro registro en BankcoUserWallet, Firmwaremobil: " + model.firmwareMobil + " RegisterTermsSyncAsync");

            var urlRequest = _bankColombiaWSTermsUrlsSettings.Url + _bankColombiaWSTermsUrlsSettings.UrlRegisterTerms;
            var objAuth = await _bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(_bankColombiaApiScope.ScopeWalletSyncRegisterTerms);
            var modelRequest = _mapper.Map<BankCoWSRegisterTermsRequestDto>(model);
            modelRequest.data.termsCondition.thirdPartyClauses = new ThirdPartyWSRegisterTermsRequest();
            modelRequest.data.termsCondition.thirdPartyClauses.acceptanceDate = DateTime.Now.Date.ToString("yyyy-MM-dd"); // Buscar en bankCoUserWallet por cognito
            var content = JsonConvert.SerializeObject(modelRequest);
            var objRegisterTerms = await _bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoWSRegisterTermsResponseDto>(urlRequest, objAuth.Access_Token,content, "wsRegisterTerms:" + userBankco.Key, model.ip, model.firmwareMobil);
            if (objRegisterTerms == null)
                throw new Exception("El punto final de registrar terminos de sincronizacion bancolombia respondio nulo");
  
            if (objRegisterTerms.responseCode >= 200 && objRegisterTerms.responseCode <= 299 )
            {
                var objUserWallet = SetBankCoUserWallet(model.firmwareMobil, "SUCCESS", model.data.termsCondition.walletTerms.version,model.data.security.enrollmentKey);
                var objDbUserWallet = await _bankCoUserWalletRepository.UpdateBankCoUserWalletAsync(objUserWallet, "registerTerms");
                await _unitOfWork.SaveChangesAsync();
            }

            return objRegisterTerms;
        }


        private BankcoUserWallet SetBankCoUserWallet(string firmwareMobil, string respuesta,string version,string enrollmentKey)
        {
            respuesta = respuesta.ToLower();
            var objBool = (respuesta.Contains("success")) ? true : false;

            return HelperBankCoWalletUser.SetBankCoUserWallet(firmwareMobil,
                                                              string.Empty, //firstName
                                                              string.Empty, //firstSurname
                                                              string.Empty, //DocumentType
                                                              string.Empty, // DocumentNumber
                                                              DateTime.Now.Date, //birthDate
                                                              null,//issuedDate
                                                              string.Empty, //email
                                                              string.Empty, //emailNoPrivate
                                                              string.Empty, //mobilePhoneNumber
                                                              Convert.ToInt32(version), //version
                                                              enrollmentKey, //enrollmentKey,
                                                              string.Empty,//Key
                                                              string.Empty,//RelationShipId
                                                              true,//Syncronization
                                                              DateTime.Now, // CreateDate
                                                              false, //UserEnabled
                                                              string.Empty, string.Empty, //PinPassword, NumberMasked
                                                              DateTime.Now); // TyCAceptanceDate

        }
    }
}
