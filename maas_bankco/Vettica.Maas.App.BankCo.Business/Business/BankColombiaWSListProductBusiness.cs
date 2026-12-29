using AutoMapper;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Common.Application;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaWSListProductBusiness : IBankColombiaWSListProductBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaWSWalletUrlsSettings _bankColombiaWSWalletUrlsSettings;
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly IUserMaasAppRepository _userMaasAppRepository;
        private readonly IMapper _mapper;

        public BankColombiaWSListProductBusiness(IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                  IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                  IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                                  BankColombiaWSWalletUrlsSettings bankColombiaWSWalletUrlsSettings,
                                                  IBankCoUserWalletRepository bankCoUserWalletRepository,
                                                  IUserMaasAppRepository userMaasAppRepository,
                                                  IMapper mapper)
        {
            this._bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            this._bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            this._bankColombiaWSWalletUrlsSettings = bankColombiaWSWalletUrlsSettings;
            this._bankColombiaApiScope = bankColombiaApiScope.Value;
            this._bankCoUserWalletRepository = bankCoUserWalletRepository;
            this._userMaasAppRepository = userMaasAppRepository;
            this._mapper = mapper;
        }

        public async Task<BankCoWSWalletListProductResponseDto> WalletListProductSyncAsync(WSWalletListProductRequestDto model)
        {
            var userBankco = await this._bankCoUserWalletRepository.GetBankCoUserWalletEnableByFirmwareMobilAsync(model.firmwareMobil, false);
            var urlRequest = this._bankColombiaWSWalletUrlsSettings.Url + this._bankColombiaWSWalletUrlsSettings.UrlListProduct;
            var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScope.ScopeWalletSync);
            var modelRequest = this._mapper.Map<BankCoWSWalletListProductRequestDto>(model);
            var content = JsonConvert.SerializeObject(modelRequest);
            var objListProduct = await this._bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoWSWalletListProductResponseDto>(urlRequest, objAuth.Access_Token, content, "wsWalletListProduct:" + userBankco.Key, model.ip, model.firmwareMobil);
            if (objListProduct == null)
                throw new Exception("El punto final lista productos de sincronizacion bancolombia respondio nulo");

            if (objListProduct.responseCode >= 200 && objListProduct.responseCode <= 299)
            {

                if (objListProduct.data.accounts.Count == 0)
                {
                    objListProduct.responseCode = 404;
                    objListProduct.httpMessage = "Bancolombia respondio con una lista de productos vacia";
                    return objListProduct;
                }

                var fourLastPhoneNumberDigits = objListProduct.data.accounts[0].numberMasked.Substring(objListProduct.data.accounts[0].numberMasked.Length - 4);
                var listUserMaasApp = await this._userMaasAppRepository.GetUserMaasAppListAsync(model.firmwareMobil);
                if (listUserMaasApp == null || listUserMaasApp.Count == 0)
                {
                    objListProduct.responseCode = 405;
                    objListProduct.httpMessage = "No existen registros asociados en UserMaasApp";
                    return objListProduct;
                }

                var userMaas = listUserMaasApp.Where(x => x.FirmwareMobile == model.firmwareMobil && x.PhoneNumber.EndsWith(fourLastPhoneNumberDigits)).FirstOrDefault();
                if (userMaas == null)
                {
                    objListProduct.responseCode = 406;
                    objListProduct.httpMessage = "406 - El numero enviado, no coincide con " + objListProduct.data.accounts[0].numberMasked + " en UserMaasApp";
                    return objListProduct;
                }

                var objUserWallet = SetBankCoUserWallet(model.firmwareMobil, objListProduct.data.accounts[0].numberMasked);
                var objDbUserWallet = await _bankCoUserWalletRepository.UpdateBankCoUserWalletAsync(objUserWallet, "listProduct");
            }

            return objListProduct;
        }

        private BankcoUserWallet SetBankCoUserWallet(string firmwareMobil, string numberMasked)
        {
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
                                                              0, //version
                                                              string.Empty, //enrollmentKey,
                                                              string.Empty,//Key
                                                              string.Empty,//RelationShipId
                                                              true,//Syncronization
                                                              DateTime.Now, // CreateDate
                                                              false, //UserEnabled
                                                              string.Empty,//PinPassword
                                                              numberMasked);// NumbberMasked

        }
    }
}
