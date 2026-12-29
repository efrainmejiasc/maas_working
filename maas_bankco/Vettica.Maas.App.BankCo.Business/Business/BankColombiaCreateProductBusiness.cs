using AutoMapper;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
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
    public  class BankColombiaCreateProductBusiness: IBankColombiaCreateProductBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaProductsUrlsSettings _bankColombiaProductsUrlsSettings;
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly IOtpConfirmationRepository _otpConfirmationRepository;
        private readonly IUserMaasAppRepository _userMaasAppRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BankColombiaCreateProductBusiness(BankColombiaProductsUrlsSettings bankColombiaProductsUrlsSettings,
                                                 IBankColombiaAuthBusiness bankColombiaAuthBusiness, 
                                                 IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                 IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                                 IBankCoUserWalletRepository bankCoUserWalletRepository,
                                                 IOtpConfirmationRepository otpConfirmationRepository,
                                                 IUserMaasAppRepository userMaasAppRepository,
                                                 IUnitOfWork unitOfWork,
                                                 IMapper mapper)
        {
            this._bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            this._bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            this._bankColombiaProductsUrlsSettings = bankColombiaProductsUrlsSettings;
            this._bankColombiaApiScope = bankColombiaApiScope.Value;
            this._bankCoUserWalletRepository = bankCoUserWalletRepository;
            this._otpConfirmationRepository = otpConfirmationRepository;
            this._userMaasAppRepository = userMaasAppRepository;
            this._unitOfWork = unitOfWork;
            this._mapper = mapper;
        }

        public async Task<BankCoCreateProductResponseDto> CreateProductBusinessAsync(CreateProductRequestDto model)
        {
            string operatingSystemEncode = Regex.Replace(model.operatingSystem, @"[^a-zA-Z0-9]", "");
            string operator1Encode = Regex.Replace(model.operator1, @"[^a-zA-Z0-9]", "");
            string deviceModelEncode = Regex.Replace(model.deviceModel, @"[^a-zA-Z0-9]", "");

            var urlRequest = _bankColombiaProductsUrlsSettings.Url + _bankColombiaProductsUrlsSettings.UrlCreateProduct;
            var objAuth = await _bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(_bankColombiaApiScope.ScopeProductManagement);
            var modelRequest = _mapper.Map<BankCoCreateProductRequestDto>(model);
            var content = JsonConvert.SerializeObject(modelRequest);
            var objCreateProduct = await _bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoCreateProductResponseDto>(urlRequest, objAuth.Access_Token, content, "createProduct", model.ip, model.firmwareMobil, "", 
                                                                                                                                                                                                           operatingSystemEncode, 
                                                                                                                                                                                                           deviceModelEncode, 
                                                                                                                                                                                                           model.osVersion, 
                                                                                                                                                                                                           operator1Encode);
            if (objCreateProduct == null)
                throw new Exception("El punto final de crear producto de bancolombia no responde");

            if (objCreateProduct.responseCode >= 200 && objCreateProduct.responseCode <= 299)
            {
                var objUserWallet = SetBankCoUserWallet(model.firmwareMobil, objCreateProduct.data.customer.Identification.RelationshipId,objCreateProduct.data.productDetails.masked);
                var objDbUserWallet = await _bankCoUserWalletRepository.UpdateBankCoUserWalletAsync(objUserWallet, "createProduct");
                objCreateProduct.data.confirmId = CreateConfirmIdForPinPasswordRegistry(model);
                await _unitOfWork.SaveChangesAsync();
            }

            return objCreateProduct;
        }

        private string CreateConfirmIdForPinPasswordRegistry(CreateProductRequestDto model)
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

        private BankcoUserWallet SetBankCoUserWallet(string firmwareMobil, string relationShipId,string numberMasked)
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
                                                              string.Empty, //enrollmentKey,
                                                              string.Empty,//Key
                                                              relationShipId,//RelationShipId
                                                              !objBool,//Syncronization
                                                              DateTime.Now, // CreateDate
                                                              objBool, //UserEnabled
                                                              string.Empty,//PinPassword
                                                              numberMasked);// NumbberMasked

        }
    }
}
