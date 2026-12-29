using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWTokenizeCustomerCardBusiness : IPWTokenizeCustomerCardBusiness
    {
        private readonly IMapper _mapper;
        private readonly PWAuthSettings _pwAuthSettings;
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWHttpRequestService _pwHttpRequestservice;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IPWBinCardTypeBusiness _binCardTypeBusiness;
        private readonly IPWRestrictionAddCardBusiness _pwRestrictionAddCardBusiness;
        private readonly IPWCardVerificationPayBusiness _pWCardVerificationPayBusiness;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;

        public PWTokenizeCustomerCardBusiness(IMapper mapper,
                                              IPWHttpRequestService pwHttpRequestservice,
                                              PWEndPointUrlSettings endPointUrlSettings,
                                              PWAuthSettings pwAuthSettings,
                                              IAplicationRepository aplicationRepository,
                                              IAppCryptographySecurityBussiness appCryptographySecurityBussiness,
                                              IPWBinCardTypeBusiness binCardTypeBusiness,
                                              IPWRestrictionAddCardBusiness pwRestrictionAddCardBusiness,
                                              IPWCardVerificationPayBusiness pWCardVerificationPayBusiness)
        {
            this._mapper = mapper;
            this._pwHttpRequestservice = pwHttpRequestservice;
            this._endPointUrlSettings = endPointUrlSettings;
            this._pwAuthSettings = pwAuthSettings;
            this._aplicationRepository = aplicationRepository;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
            this._binCardTypeBusiness = binCardTypeBusiness;
            this._pwRestrictionAddCardBusiness = pwRestrictionAddCardBusiness;
            this._pWCardVerificationPayBusiness = pWCardVerificationPayBusiness;
        }

        public async Task<PWTokenizeCustomerCardResponseDto> TokenizeCustomerCardBusinessAsync(TokenizeCustomerCardRequestDto model)
        {
            if (!Guid.TryParse(model.cognitoUserId, out var guidCognitoUserId))
                return SetNotTokenize(400, false, "El identificador de usuario tiene un formato inválido");

            var userMaasAppClient = await RetrieveUserMaasAppAsync(guidCognitoUserId);
            if (userMaasAppClient == null)
                return SetNotTokenize(404, false, "El usuario no encontrado en UserMaasApp");

            var validate = ValidateRequestTokenize(model);
            if (validate != null)
                return validate;

            var lastFour = model.card_pan.Substring(model.card_pan.Length - 4);
            var expireDate = model.card_expiry_month + "/" + model.card_expiry_year;

            var modulesPaymentMethodCard = await RetrieveModulesPaymentMethodCardAsync();
            if (modulesPaymentMethodCard == null)
                return SetNotTokenize(422, false, "No existen registros en ModulePaymentMethodCard");

            var typePlCheck = string.Empty;
            var responseBinCardType = await this._binCardTypeBusiness.BinCardTypeAsync(model.card_pan);
            if (responseBinCardType.httpCode >= 200 && responseBinCardType.httpCode <= 299 && responseBinCardType.data != null)
            {
                typePlCheck = responseBinCardType.data.tipo_producto;
                if (!typePlCheck.Equals("credito", StringComparison.OrdinalIgnoreCase))
                    return SetNotTokenize(422, false, "El tipo de tarjeta no es credito");
            }
            else
                return SetNotTokenize(422, false, "Error al consultar el tipo de tarjeta con BIN");

            var modelRequest = this._mapper.Map<PWTokenizeCustomerCardRequestDto>(model);
            modelRequest.idterminal = GetTerminalId(modulesPaymentMethodCard, model.modulePaymentMethodCardId);

            var requestRestrictionAddCard = SetRestrinctionAddCardRequest(model.cognitoUserId, lastFour, expireDate, typePlCheck);
            var validateRestrictionAddCard = await this._pwRestrictionAddCardBusiness.RestrictionAddCardAsync(requestRestrictionAddCard);
            if (validateRestrictionAddCard.httpCode != 200)
                return SetNotTokenize(validateRestrictionAddCard.httpCode, validateRestrictionAddCard.statusRequest, validateRestrictionAddCard.moreInformation);

            var objTokenizeCustomerCard = await this._pwHttpRequestservice.PostHttpRequestApiTc<PWTokenizeCustomerCardRequestDto,
                                                                                                PWTokenizeCustomerCardResponseDto>
                                                                                                (this._endPointUrlSettings.TokenizeCustomerCard,
                                                                                                 modelRequest,
                                                                                                 model.cognitoUserId);


            if (objTokenizeCustomerCard.httpCode >= 200 && objTokenizeCustomerCard.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objTokenizeCustomerCard.objJson))
                {
                    objTokenizeCustomerCard.data = JsonConvert.DeserializeObject<TokenizeCustomerCardResponse>(objTokenizeCustomerCard.objJson);

                    var tokenizeCustomerCard = await InsertPWTokenizeCustomerCardAsync(model, modelRequest, objTokenizeCustomerCard, lastFour, expireDate);

                    var customerCard = await RetrieveLstPWCustomerCardAsync(model);


                    var objCustomerCard = customerCard.FirstOrDefault(x => x.CognitoUserId == model.cognitoUserId &&
                                                                      this._appCryptographySecurityBussiness.Decrypted(x.CardExpiration) == expireDate &&
                                                                      this._appCryptographySecurityBussiness.Decrypted(x.CardLastFourNumber) == lastFour);

                    var lastFourEncrypted = this._appCryptographySecurityBussiness.Encrypted(lastFour);
                    var expiryDateEncrypted = this._appCryptographySecurityBussiness.Encrypted(expireDate);

                    var pwCustomerCard = await InsertUpdatePWCustomerCardAsync(model,
                                                                               objCustomerCard,
                                                                               tokenizeCustomerCard,
                                                                               objTokenizeCustomerCard,
                                                                               lastFourEncrypted,
                                                                               expiryDateEncrypted,
                                                                               typePlCheck);

                    var cardVerificationPay = await CardVerificationPayAsync(model, pwCustomerCard, tokenizeCustomerCard);

                    if (!cardVerificationPay.statusRequest)
                    {
                        await DeleteCardOnFailedAsync(tokenizeCustomerCard.PwTokenizeCustomerCardId, pwCustomerCard.PwCustomerCardId);
                        return cardVerificationPay;
                    }

                    await ReplaceModulePaymentMethodUserCardAsync(model, pwCustomerCard.PwCustomerCardId, modulesPaymentMethodCard);

                }
                else
                    objTokenizeCustomerCard.moreInformation = "Payments Way respondio OK, pero sin datos";

                objTokenizeCustomerCard.data.reference = model.idtransaction.ToString();
            }


            return objTokenizeCustomerCard;
        }


        #region METODOS_PRIVADOS
        private async Task<UserMaasApp> RetrieveUserMaasAppAsync(Guid guidCognitoUserId)
        {
            Expression<Func<UserMaasApp, bool>> um = e => e.CognitoUserId == guidCognitoUserId && e.IsEnable;
            var userMaasAppClient = await this._aplicationRepository.GetLastFirstOrDefaultAsync(um);

            return userMaasAppClient;
        }

        private PWTokenizeCustomerCardResponseDto SetNotTokenize(int httpCode,
                                                                 bool statusRequest,
                                                                 string moreInformation)
        {
            var tokenizeResponse = new PWTokenizeCustomerCardResponseDto()
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation
            };

            return tokenizeResponse;
        }

        private PWTokenizeCustomerCardResponseDto ValidateRequestTokenize(TokenizeCustomerCardRequestDto model)
        {
            var containSpecialCharacter = Utilities.ContainOnlyLetter(model.card_holder.Replace(" ", ""));
            if (containSpecialCharacter)
                return SetNotTokenize(422, false, "Las propiedades de nombres solo pueden contener letras");

            var containOnlyNumber = Utilities.ContainOnlyNumber(model.card_pan);
            if (containOnlyNumber)
                return SetNotTokenize(422, false, "El numero de tarjeta solo debe contener numeros");


            if (!ValidateCard(model.card_pan))
                return SetNotTokenize(422, false, "El numero de tarjeta no es valido");

            return null;
        }

        private static Boolean ValidateCard(String cardNumber)
        {
            bool validationDouble = true;
            int sum = 0;
            int checkDigit = 0;

            for (int number = cardNumber.Length - 2; number >= 0; number--)
            {
                int digit = (Int32)Char.GetNumericValue(cardNumber, number);

                if (validationDouble)
                {
                    if (digit > 4)
                        sum += digit * 2 - 9;
                    else
                        sum += digit * 2;
                }
                else
                    sum += digit;

                validationDouble = !validationDouble;
            }

            //checkDigit = 10 - (sum % 10);
            checkDigit = (10 - (sum % 10)) % 10;  // Asegura que sea 0-9

            return Char.GetNumericValue(cardNumber[^1]) == checkDigit;
        }

        private async Task<List<ModulePaymentMethodCard>> RetrieveModulesPaymentMethodCardAsync()
        {
            Expression<Func<ModulePaymentMethodCard, bool>> ex = e => true;
            var modulesPaymentMethodCard = await _aplicationRepository.GetToListAsync(ex);

            return modulesPaymentMethodCard;
        }

        private int GetTerminalId(List<ModulePaymentMethodCard> modules, int id)
        {
            return this._pwAuthSettings.TerminalIdCabify;
        }

        private RestrictionAddCardRequestDto SetRestrinctionAddCardRequest(string cognitoUserId,
                                                                           string lastFourNumber,
                                                                           string expiryDate,
                                                                           string typePlCheck)
        {
            return new RestrictionAddCardRequestDto
            {
                cognitoUserId = cognitoUserId,
                card_last_four_number = lastFourNumber,
                card_expiry = expiryDate,
                typePl = typePlCheck
            };
        }
        private PWTokenizeCustomerCard SetTokenizeCustomerCardDB(PWTokenizeCustomerCardRequestDto req,
                                                                 PWTokenizeCustomerCardResponseDto res,
                                                                 string cognitoUserId,
                                                                 string lastFourEncrypted,
                                                                 string expireEncrypted)
        {
            var tokenizeCustomerCard = new PWTokenizeCustomerCard()
            {
                CardHolder = req.card_holder,
                AuthorizeData = req.autorizacionDatos,
                PwResponseCustomerId = res.data.customerId,
                PwResponseTokenizeId = res.data.id,
                PwResponseToken = res.data.token,
                CognitoUserId = cognitoUserId,
                PwResponseBank = res.data.bank.Length > 50 ? res.data.bank.Substring(0, 50) : res.data.bank,
                PwResponseCountry = res.data.country,
                PwResponseBrand = res.data.brand,
                PwResponseTransactionId = req.idtransaction.ToString(),
                CardLastFourNumber = lastFourEncrypted,
                CardExpiration = expireEncrypted,
                SaveCardSecure = false
            };

            return tokenizeCustomerCard;
        }

        private async Task<PWTokenizeCustomerCard> InsertPWTokenizeCustomerCardAsync(TokenizeCustomerCardRequestDto model,
                                                                                     PWTokenizeCustomerCardRequestDto modelRequest,
                                                                                     PWTokenizeCustomerCardResponseDto modelResponse,
                                                                                     string lastFour,
                                                                                     string expireDate)
        {
            var lastFourEncrypted = this._appCryptographySecurityBussiness.Encrypted(lastFour);
            var expiryDateEncrypted = this._appCryptographySecurityBussiness.Encrypted(expireDate);

            var tokenizeCustomerCard = SetTokenizeCustomerCardDB(modelRequest, modelResponse, model.cognitoUserId, lastFourEncrypted, expiryDateEncrypted);
            tokenizeCustomerCard = await this._aplicationRepository.InsertAsync(tokenizeCustomerCard);

            return tokenizeCustomerCard;
        }

        private async Task<List<PWCustomerCard>> RetrieveLstPWCustomerCardAsync(TokenizeCustomerCardRequestDto model)
        {
            Expression<Func<PWCustomerCard, bool>> exx = e => e.CognitoUserId == model.cognitoUserId;
            var customerCard = await this._aplicationRepository.GetToListAsync(exx);

            return customerCard;
        }

        private PWCustomerCard SetPwCustomerCard(string lastFourEncrypted,
                                                 string cognitoUserId,
                                                 DateTime createDate,
                                                 string cardExpiration,
                                                 string responseBank,
                                                 string responseBrand,
                                                 string token,
                                                 string cardType,
                                                 bool defaultCard,
                                                 int customerCardId = 0)
        {
            var pwCustomerCard = new PWCustomerCard()
            {
                PwCustomerCardId = customerCardId,
                CardLastFourNumber = lastFourEncrypted,
                CardExpiration = cardExpiration,
                CreateDate = createDate,
                Enabled = true,
                CognitoUserId = cognitoUserId,
                PwResponseBank = responseBank,
                PwResponseBrand = responseBrand,
                PwResponseToken = token,
                CardType = cardType,
                DefaultCard = defaultCard,
                SaveCardSecure = false
            };

            return pwCustomerCard;
        }

        private async Task<PWCustomerCard> InsertUpdatePWCustomerCardAsync(TokenizeCustomerCardRequestDto model,
                                                                           PWCustomerCard objCustomerCard,
                                                                           PWTokenizeCustomerCard tokenizeCustomerCard,
                                                                           PWTokenizeCustomerCardResponseDto objTokenizeCustomerCard,
                                                                           string lastFourEncrypted,
                                                                           string expiryDateEncrypted,
                                                                           string typePlCheck)
        {
            PWCustomerCard pwCustomerCard;

            if (objCustomerCard != null)
            {
                pwCustomerCard = SetPwCustomerCard(lastFourEncrypted,
                                                   model.cognitoUserId,
                                                   objCustomerCard.CreateDate,
                                                   expiryDateEncrypted,
                                                   tokenizeCustomerCard.PwResponseBank,
                                                   tokenizeCustomerCard.PwResponseBrand,
                                                   objTokenizeCustomerCard.data.token,
                                                   typePlCheck,
                                                   false,
                                                   objCustomerCard.PwCustomerCardId);

                pwCustomerCard = await this._aplicationRepository.UpdateAsync(pwCustomerCard);
            }
            else
            {
                pwCustomerCard = SetPwCustomerCard(lastFourEncrypted,
                                                   model.cognitoUserId,
                                                   Utilities.TimeColombia(),
                                                   expiryDateEncrypted,
                                                   tokenizeCustomerCard.PwResponseBank,
                                                   tokenizeCustomerCard.PwResponseBrand,
                                                   objTokenizeCustomerCard.data.token,
                                                   typePlCheck,
                                                   false);

                pwCustomerCard = await this._aplicationRepository.InsertAsync(pwCustomerCard);
            }

            return pwCustomerCard;
        }

        public async Task ReplaceModulePaymentMethodUserCardAsync(TokenizeCustomerCardRequestDto model, int pwCustomerCardId, List<ModulePaymentMethodCard> moduleServices)
        {
            var modules = moduleServices?.Where(x => x.OnlyCredit && x.Enabled).ToList();
            if (modules?.Any() == true)
            {
                var moduleIds = modules.Select(m => m.ModulePaymentMethodCardId).ToList();
                Expression<Func<ModulePaymentMethodUserCard, bool>> creditFilter = e => e.CognitoUserId == model.cognitoUserId;
                var existingCreditCards = await this._aplicationRepository.GetToListAsync(creditFilter);

                if (existingCreditCards.Any())
                    await this._aplicationRepository.DeleteRangeAsync(existingCreditCards);

                var cardsToInsert = new List<ModulePaymentMethodUserCard>();

                foreach (var module in modules)
                {
                    var newCreditCard = SetNewCard(model.cognitoUserId, pwCustomerCardId, module.ModulePaymentMethodCardId);
                    cardsToInsert.Add(newCreditCard);
                }

                if (cardsToInsert.Any())
                    await this._aplicationRepository.InsertAsync(cardsToInsert);
            }

        }

        private async Task<PWTokenizeCustomerCardResponseDto> CardVerificationPayAsync(TokenizeCustomerCardRequestDto model,
                                                                                       PWCustomerCard pwCustomerCard,
                                                                                       PWTokenizeCustomerCard tokenizeCustomerCard)
        {
            var modulePaymentMethodCard = new ModulePaymentMethodCard();

            try
            {
                if (model.modulePaymentMethodCardId > 0)
                {
                    var modulesPaymentMethodCard = await RetrieveModulesPaymentMethodCardAsync();
                    modulePaymentMethodCard = modulesPaymentMethodCard.FirstOrDefault(x => x.ModulePaymentMethodCardId == model.modulePaymentMethodCardId);
                }

                var moduleName = model.modulePaymentMethodCardId > 0 ? modulePaymentMethodCard.ModuleName : "TokenizeCard";
                var cardVerificationRequest = SetCardVerificationPay(model.cognitoUserId, model.idtransaction.ToString(), "VERIFICATION PAY", string.Empty, pwCustomerCard.PwCustomerCardId, moduleName);
                var cardVerificationPay = await this._pWCardVerificationPayBusiness.CardVerificationPayBusinessAsync(cardVerificationRequest);

                if (cardVerificationPay.statusRequest)
                    return SetNotTokenize(200, true, "Validacion de ejecucion de pago exitosa");
                else
                    return SetNotTokenize(422, false, "Validacion de ejecucion de pago fallida");
            }
            catch (Exception errorVerify)
            {
                await DeleteCardOnFailedAsync(tokenizeCustomerCard.PwTokenizeCustomerCardId, pwCustomerCard.PwCustomerCardId);
                Console.WriteLine(errorVerify.StackTrace);
                return SetNotTokenize(422, false, "Validacion de ejecucion de pago fallida - ERROR: " + errorVerify.Message);
            }
        }


        private async Task DeleteCardOnFailedAsync(int pwTokenizeCustomerCardId, int pwCustomerCardId)
        {
            await this._aplicationRepository.DeleteAsync<PWTokenizeCustomerCard>(e => e.PwTokenizeCustomerCardId == pwTokenizeCustomerCardId);
            await this._aplicationRepository.DeleteAsync<PWCustomerCard>(e => e.PwCustomerCardId == pwCustomerCardId);
        }

        private CardVerificationPayRequestDto SetCardVerificationPay(string cognitoUserId,
                                                              string transactionId,
                                                              string description,
                                                              string dynamic_descriptor,
                                                              int pwCustomerCardId,
                                                              string moduleName)
        {
            var cardVerificationPay = new CardVerificationPayRequestDto()
            {
                cognitoUserId = cognitoUserId,
                reference = transactionId,
                description = description,
                dynamic_descriptor = dynamic_descriptor,
                pwCustomerCardId = pwCustomerCardId,
                moduleName = moduleName
            };

            return cardVerificationPay;
        }

        private ModulePaymentMethodUserCard SetNewCard(string cognitoUserId, int pwCustomerCardId, int modulePaymentMethodCardId)
        {
            return new ModulePaymentMethodUserCard
            {
                CognitoUserId = cognitoUserId,
                PwCustomerCardId = pwCustomerCardId,
                ModulePaymentMethodCardId = modulePaymentMethodCardId,
                Enabled = true
            };
        }
        #endregion
    }
}

