using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using System.Globalization;
using System;
using Vettica.Maas.App.BankCo.Business.Exceptions;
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
using static Org.BouncyCastle.Bcpg.Attr.ImageAttrib;
using Vettica.Maas.App.BankCo.Data.Repositories;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaGetTermsConditionsBusiness : IBankColombiaGetTermsConditionsBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaProductsUrlsSettings _bankColombiaProductsUrlsSettings;
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly IUserMaasAppRepository _userMaasAppRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;


        public BankColombiaGetTermsConditionsBusiness(BankColombiaProductsUrlsSettings bankColombiaProductsUrlsSettings,
                                                      IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                      IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                                      IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                      IBankCoUserWalletRepository bankCoUserWalletRepository,
                                                      IUserMaasAppRepository userMaasAppRepository,
                                                      IHttpContextAccessor httpContextAccessor,
                                                      IUnitOfWork unitOfWork,
                                                      IMapper mapper)
        {
            _bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            _bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            _bankColombiaApiScope = bankColombiaApiScope.Value;
            _bankColombiaProductsUrlsSettings = bankColombiaProductsUrlsSettings;
            _bankCoUserWalletRepository = bankCoUserWalletRepository;
            _httpContextAccessor = httpContextAccessor;
            _userMaasAppRepository = userMaasAppRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BankCoTermsConditionsResponseDto> GetTermsConditionsBusinessAsync(CustomerTermsRequestDto model)
        {

            var urlRequest = _bankColombiaProductsUrlsSettings.Url + _bankColombiaProductsUrlsSettings.UrlGetTermsConditions;
            var objAuth = await _bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(_bankColombiaApiScope.ScopeProductManagement);
            var modelRequest = _mapper.Map<BankCoCustomerTermsRequestDto>(model);
            var content = JsonConvert.SerializeObject(modelRequest);
            var objTermsConditions = await _bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoTermsConditionsResponseDto>(urlRequest, objAuth.Access_Token, content, string.Empty, model.ip, model.firmwareMobil);
            if (objTermsConditions == null)
                throw new Exception("El punto final de obtener terminos y condiciones de bancolombia respondio nulo");

            if (objTermsConditions.responseCode >= 200 && objTermsConditions.responseCode <= 299)
            {
                var objUserWallet = SetBankCoUserWallet(model.firmwareMobil,
                                                        model.data.customer.identification.type,
                                                        model.data.customer.identification.number,
                                                        objTermsConditions.security.enrollmentKey);

                if (DateOnly.TryParseExact(model.data.customer.identification.issuedDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var issuedDate))
                    objUserWallet.IssuedDate = issuedDate;

                var objUserBankcoWallet = await this._bankCoUserWalletRepository.GetBankCoUserWalletByDocumentAsync(model.data.customer.identification.number);
                objUserWallet.CognitoUserId = GetCongnitoUserId();
                var userMaasApp = await _userMaasAppRepository.Get(x => x.FirmwareMobile == model.firmwareMobil).OrderByDescending(x => x.CreateDate).FirstOrDefaultAsync(); //TODO change query for CognitoUserId

                if (objUserBankcoWallet == null)
                {
                    await this._bankCoUserWalletRepository.InsertBankCoUserWalletAsync(objUserWallet);
                }
                else if (!objUserBankcoWallet.UserEnabled)
                {
                    await this._bankCoUserWalletRepository.UpdateBankCoUserWalletAsync(objUserWallet, "getTermsConditions");
                }
                else if (objUserBankcoWallet.UserEnabled)
                {
                    var objCustomerExists = new BankCoTermsConditionsResponseDto();
                    objCustomerExists.responseCode = 404;
                    objCustomerExists.httpMessage = "El usuario de identificacion: " + model.data.customer.identification.number + " ya se encuentra registrado";
                    return objCustomerExists;
                }

                if (DateOnly.TryParseExact(model.data.customer.identification.issuedDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateExpedition))
                {
                    userMaasApp.DateExpedition = dateExpedition;
                    _userMaasAppRepository.Update(userMaasApp);
                }

                await _unitOfWork.SaveChangesAsync();
            }

            return objTermsConditions;
        }

        private Guid GetCongnitoUserId()
        {
            if (!_httpContextAccessor.HttpContext.Request.Headers.TryGetValue(EventLogConstants.CognitoUserIdHeaderName, out var headerCognitoUserIdValue))
                throw new BusinessException("CognitoUserIdHeader Required", StatusCodes.Status422UnprocessableEntity);

            var cognitoUserId = headerCognitoUserIdValue.FirstOrDefault() ?? null;

            if (string.IsNullOrEmpty(cognitoUserId))
                throw new BusinessException("CognitoUserIdHeader Required", StatusCodes.Status422UnprocessableEntity);

            return Guid.Parse(cognitoUserId);
        }

        private BankcoUserWallet SetBankCoUserWallet(string firmwareMobil, string documentType, string documentNumber, string enrollmentKey)
        {
            return HelperBankCoWalletUser.SetBankCoUserWallet(firmwareMobil,
                                                              string.Empty, //firstName
                                                              string.Empty, //firstSurname
                                                              documentType, //DocumentType
                                                              documentNumber, // DocumentNumber
                                                              DateTime.Now.Date, //birthDate
                                                              null, //issuedDate
                                                              string.Empty, //email
                                                              string.Empty, //emailNoPrivate
                                                              string.Empty, //mobilePhoneNumber
                                                              0, //version
                                                              enrollmentKey, //enrollmentKey,
                                                              string.Empty,//Key
                                                              string.Empty,//RelationShipId
                                                              false,//Syncronization
                                                              DateTime.Now, // CreateDate
                                                              false,//UserEnabled
                                                              string.Empty, string.Empty);//PinPassword, NumberMasked

        }
    }
}
