using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Globalization;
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

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaWSValidateCustomerBusiness : IBankColombiaWSValidateCustomerBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaWSCustomerUrlsSettings _bankColombiaWSCustomerUrlsSettings;
        private readonly IUserMaasAppRepository _userMaasAppRepository;
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BankColombiaWSValidateCustomerBusiness> _logger;
        private readonly IMapper _mapper;

        public BankColombiaWSValidateCustomerBusiness(IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                                      IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                                      IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                                      BankColombiaWSCustomerUrlsSettings bankColombiaWSCustomerUrlsSettings,
                                                      IUserMaasAppRepository userMaasAppRepository,
                                                      IBankCoUserWalletRepository bankCoUserWalletRepository,
                                                      IHttpContextAccessor httpContextAccessor,
                                                      IUnitOfWork unitOfWork,
                                                      ILogger<BankColombiaWSValidateCustomerBusiness> logger,
                                                      IMapper mapper)
        {
            this._bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            this._bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            this._bankColombiaWSCustomerUrlsSettings = bankColombiaWSCustomerUrlsSettings;
            this._bankColombiaApiScope = bankColombiaApiScope.Value;
            this._userMaasAppRepository = userMaasAppRepository;
            this._bankCoUserWalletRepository = bankCoUserWalletRepository;
            _httpContextAccessor = httpContextAccessor;
            _unitOfWork = unitOfWork;
            this._mapper = mapper;
            _logger = logger;
        }

        public async Task<BankCoWSCustomerValidateResponseDto> WalletSyncCustomerValidateAsync(WSCustomerValidateRequestDto model)
        {
            try
            {
                var users = await this._userMaasAppRepository.UpdateUserMaasApp(model.firmwareMobil, model.phoneNumber, model.firstName, model.firstSurname, model.data.customer.identification.number);
                _logger.LogDebug("Users: {0}", users);
                if (users.Count == 0)
                {
                    var objCustomerMassAppNootExist = new BankCoWSCustomerValidateResponseDto();
                    objCustomerMassAppNootExist.responseCode = 404;
                    objCustomerMassAppNootExist.httpMessage = "No existe en UserMaasApp el usuario Activo de Firmware: " + model.firmwareMobil;
                    return objCustomerMassAppNootExist;
                }

                var user = users.Where(x => x.FirstName != null && x.Email != null).FirstOrDefault();
                var urlRequest = this._bankColombiaWSCustomerUrlsSettings.Url + this._bankColombiaWSCustomerUrlsSettings.UrlValidateCustomer;
                var objAuth = await this._bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(this._bankColombiaApiScope.ScopeWalletSyncCustomer);

                var modelRequest = this._mapper.Map<BankCoWSCustomerValidateRequestDto>(model);

                if (string.IsNullOrEmpty(model.emailNoPrivate) && (user.Email.EndsWith("@privaterelay.appleid.com") || user.Email.EndsWith("@icloud.com")))
                    throw new BusinessException("Se debe solicitar un correo electrónico no privado");

                if (!string.IsNullOrEmpty(model.emailNoPrivate) && (model.emailNoPrivate.EndsWith("@privaterelay.appleid.com") || model.emailNoPrivate.EndsWith("@icloud.com")))
                    throw new BusinessException("Se debe solicitar un correo electrónico no privado");

                var content = JsonConvert.SerializeObject(modelRequest);

                var objCustomerValidate = await this._bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoWSCustomerValidateResponseDto>(urlRequest, objAuth.Access_Token, content, "validateCustomerSync", model.ip, model.firmwareMobil);
                if (objCustomerValidate == null)
                    throw new Exception("El punto final de validar cliente sincronizacion billetera de bancolombia respondio nulo");

                if (objCustomerValidate.responseCode >= 200 && objCustomerValidate.responseCode <= 299)
                {

                    if (!DateOnly.TryParseExact(model.data.customer.identification.issuedDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var issuedDate))
                        throw new BusinessException("Se debe registrar la fecha de expedición del documento");

                    var objUserWallet = SetBankCoUserWallet(model.firmwareMobil, model.data.customer.identification.type,
                                                            model.data.customer.identification.number,
                                                            model.phoneNumber, user.FirstName,
                                                            user.FirstLastName, user.Email, model.emailNoPrivate,
                                                            objCustomerValidate.data.security.enrollmentKey,
                                                            model.birthDate, issuedDate);

                    var objUserBankcoWallet = await this._bankCoUserWalletRepository.GetBankCoUserWalletByDocumentAsync(model.data.customer.identification.number);
                    objUserWallet.CognitoUserId = GetCongnitoUserId();
                    if (objUserBankcoWallet == null)
                        await this._bankCoUserWalletRepository.InsertBankCoUserWalletAsync(objUserWallet);
                    else if (!objUserBankcoWallet.UserEnabled)
                        await this._bankCoUserWalletRepository.UpdateBankCoUserWalletAsync(objUserWallet, "customerValidate");
                    else if (objUserBankcoWallet.UserEnabled)
                    {
                        var objCustomerExists = new BankCoWSCustomerValidateResponseDto();
                        objCustomerExists.responseCode = 404;
                        objCustomerExists.httpMessage = "El usuario de identificacion: " + model.data.customer.identification.number + " ya se encuentra registrado";
                        return objCustomerExists;
                    }

                    await _unitOfWork.SaveChangesAsync();

                }
                return objCustomerValidate;
            }
            catch (Exception ex)
            {

                _logger.LogError("Error message: {0}", ex.Message);
                throw;

            }
        }

        private Guid GetCongnitoUserId()
        {
            if (!_httpContextAccessor.HttpContext.Request.Headers.TryGetValue(EventLogConstants.CognitoUserIdHeaderName, out var headerCognitoUserIdValue))
                throw new BusinessException("CognitoUserIdHeader Required", StatusCodes.Status422UnprocessableEntity);

            var cognitoUserId = headerCognitoUserIdValue.FirstOrDefault() ?? null;

            if (string.IsNullOrEmpty(cognitoUserId))
                throw new BusinessException("CognitoUserIdHeader Required", StatusCodes.Status422UnprocessableEntity);

            _logger.LogError("CognitoUserId: {0}", cognitoUserId);

            return Guid.Parse(cognitoUserId);
        }

        private BankcoUserWallet SetBankCoUserWallet(string firmwareMobil, string documentType, string documentNumber, string phoneNumber, string name, string surName, string email, string emailNoPrivate, string enrollmentKey, string birthDate, DateOnly issuedDate)
        {
            return HelperBankCoWalletUser.SetBankCoUserWallet(firmwareMobil,
                                                              name, //firstName
                                                              surName, //firstSurname
                                                              documentType, //DocumentType
                                                              documentNumber, // DocumentNumber
                                                              Convert.ToDateTime(birthDate), //birthDate
                                                              issuedDate, //birthDate
                                                              email, //email
                                                              emailNoPrivate,
                                                              phoneNumber, //mobilePhoneNumber
                                                              0, //version
                                                              enrollmentKey, //enrollmentKey,
                                                              string.Empty,//Key
                                                              string.Empty,//RelationShipId
                                                              true,//Syncronization
                                                              DateTime.Now, // CreateDate
                                                              false,//UserEnabled
                                                              string.Empty, string.Empty);//PinPassword, NumberMasked

        }
    }
}
