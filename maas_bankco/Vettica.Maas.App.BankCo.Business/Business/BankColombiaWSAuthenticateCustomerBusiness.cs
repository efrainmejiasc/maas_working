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
    public class BankColombiaWSAuthenticateCustomerBusiness : IBankColombiaWSAuthenticateCustomerBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaWSCustomerUrlsSettings _bankColombiaWSCustomerUrlsSettings;
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly IUserMaasAppRepository _userMaasAppRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BankColombiaWSAuthenticateCustomerBusiness(IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                   IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                   IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                                   BankColombiaWSCustomerUrlsSettings bankColombiaWSCustomerUrlsSettings,
                                                   IBankCoUserWalletRepository bankCoUserWalletRepository,
                                                   IUserMaasAppRepository userMaasAppRepository,
                                                   IUnitOfWork unitOfWork,
                                                   IMapper mapper)
        {
            this._bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            this._bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            this._bankColombiaWSCustomerUrlsSettings = bankColombiaWSCustomerUrlsSettings;
            this._bankColombiaApiScope = bankColombiaApiScope.Value;
            this._userMaasAppRepository = userMaasAppRepository;
            this._bankCoUserWalletRepository = bankCoUserWalletRepository;
            _unitOfWork = unitOfWork;
            this._mapper = mapper;
        }

        public async Task<BankCoWSCustomerAuthenticateResponseDto> WalletSyncCustomerAuthenticateAsync(WSCustomerAuthenticateRequestDto model)
        {
            var urlRequest = this._bankColombiaWSCustomerUrlsSettings.Url + this._bankColombiaWSCustomerUrlsSettings.UrlAuthenticateCustomer;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScope.ScopeWalletSyncCustomer);
            var modelRequest = this._mapper.Map<BankCoWSCustomerAuthenticateRequestDto>(model);
            var content = JsonConvert.SerializeObject(modelRequest);
            var objCustomerAuthenticate = await this._bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoWSCustomerAuthenticateResponseDto>(urlRequest, objAuth.Access_Token, content, string.Empty, model.ip, model.firmwareMobil);
            if (objCustomerAuthenticate == null)
                throw new Exception("El punto final de autentificacion cliente sincronizacion billetera de bancolombia respondio nulo");

            if (objCustomerAuthenticate.responseCode >= 200 && objCustomerAuthenticate.responseCode <= 299)
            {
                var objUserWallet = SetBankCoUserWallet(model, model.data.security.enrollmentKey, objCustomerAuthenticate.data.customerAuthenticate.security.sessionToken);
                var objDbUserWallet = await this._bankCoUserWalletRepository.UpdateBankCoUserWalletAsync(objUserWallet, "customerAuthenticate");

                await _unitOfWork.SaveChangesAsync();
            }

            return objCustomerAuthenticate;
        }

        private BankcoUserWallet SetBankCoUserWallet(WSCustomerAuthenticateRequestDto x, string enrollmentKey, string sessionToken)
        {
            return HelperBankCoWalletUser.SetBankCoUserWallet(x.firmwareMobil,
                                                              string.Empty,//name
                                                              string.Empty,//firstSurname
                                                              string.Empty, string.Empty,//DocumentType, DocumentNumber
                                                              DateTime.Now.Date, // biirthDate
                                                              null,
                                                              string.Empty,//email
                                                              string.Empty, //emailNoPrivate
                                                              string.Empty,//PhoneNumber
                                                              0,//VersionProduct
                                                              enrollmentKey,//enrollmentkey
                                                              sessionToken,//Key
                                                              string.Empty,//RelationShipId
                                                              true,//Syncronization
                                                              DateTime.Now,// CreateDate
                                                              false,//UserEnabled
                                                             string.Empty, string.Empty);//PinPassword, NumberMasked

        }
    }
}