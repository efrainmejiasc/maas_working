using AutoMapper;
using Newtonsoft.Json;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWSaveCardSecureBusiness : IPWSaveCardSecureBusiness
    {
        private readonly IMapper _mapper;
        private readonly PWAuthSettings _pwAuthSettings;
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWPersonRepository _pwPersonRepository;
        private readonly IPWHttpRequestService _pwHttpRequestservice;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;
        private readonly IPWRetrievePersonByDocumentBusiness _pwRetrievePersonByDocumentBusiness;

        public PWSaveCardSecureBusiness(IMapper mapper,
                                        PWAuthSettings pwAuthSettings,
                                        IPWHttpRequestService pwHttpRequestservice,
                                        PWEndPointUrlSettings endPointUrlSettings,
                                        IAplicationRepository aplicationRepository,
                                        IPWPersonRepository pwPersonRepository,
                                        IAppCryptographySecurityBussiness appCryptographySecurityBussiness,
                                        IPWRetrievePersonByDocumentBusiness pwRetrievePersonByDocumentBusiness)
        {
            this._mapper = mapper;
            this._pwAuthSettings = pwAuthSettings;
            this._pwHttpRequestservice = pwHttpRequestservice;
            this._endPointUrlSettings = endPointUrlSettings;
            this._aplicationRepository = aplicationRepository;
            this._pwPersonRepository = pwPersonRepository;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
            this._pwRetrievePersonByDocumentBusiness = pwRetrievePersonByDocumentBusiness;
        }


        public async Task<PWSaveCardSecureResponseDto> SaveCardSecureBusinessAsync(SaveCardSecureRequestDto model)
        {
            var customerId = string.Empty;
            if (string.IsNullOrEmpty(model.customer_ext_id))
            {
                var identificationNumber = (await this._pwPersonRepository.RetrievePersonByCognitoUserId(model.cognitoUserId)).IdentificationNumber;
                if (string.IsNullOrEmpty(identificationNumber))
                    return new PWSaveCardSecureResponseDto()
                    {
                        httpCode = 404,
                        moreInformation = "No se encontro el numero de identificacion en PWPerson"
                    };
                var personFromPw = await this._pwRetrievePersonByDocumentBusiness.RetrievePersonByDocumentNumberBusinessAsync(new RetrievePersonByDocumentNumberRequestDto
                {
                    cognitoUserId = model.cognitoUserId,
                    nroDocumento = identificationNumber
                }
                                                                                                                                 );
                if (personFromPw.httpCode >= 400)
                    return new PWSaveCardSecureResponseDto()
                    {
                        httpCode = personFromPw.httpCode,
                        moreInformation = personFromPw.moreInformation
                    };
                else if (personFromPw.data == null)
                    return new PWSaveCardSecureResponseDto()
                    {
                        httpCode = personFromPw.httpCode,
                        moreInformation = "Payments Way retorno un modelo vacio al consultar persona, ejecutando una orden"
                    };

                if (personFromPw?.data?.tarjetasguardadas == null || personFromPw.data.tarjetasguardadas.Count == 0)
                    return new PWSaveCardSecureResponseDto()
                    {
                        httpCode = 422,
                        moreInformation = "No se encontro el customer_ext_id"
                    };

                customerId = personFromPw.data.tarjetasguardadas[0].customerId;

                if (string.IsNullOrWhiteSpace(customerId))
                    return new PWSaveCardSecureResponseDto()
                    {
                        httpCode = 422,
                        moreInformation = "El customer_ext_id es nulo o vacio"
                    };
                model.customer_ext_id = customerId;
            }


            var modelRequest = this._mapper.Map<PWSaveCardSecureRequestDto>(model);
            modelRequest.idterminal = GetTerminalId(model.moduleName);
            modelRequest.validate = true;
            modelRequest.additional = "SaveCardSecure" + DateTime.Now.Date.ToString();
            modelRequest.customer_ext_id = model.customer_ext_id != "cs1000000000" ? "cs1000000000" : model.customer_ext_id;

            var lastFour = modelRequest.card_pan.Substring(modelRequest.card_pan.Length - 4);
            var expiryDate = model.card_expiry_month + "/" + model.card_expiry_year;

            var objsaveCardSecure = await this._pwHttpRequestservice.PostHttpRequestApiTc<PWSaveCardSecureRequestDto,
                                                                                         PWSaveCardSecureResponseDto>
                                                                                         (this._endPointUrlSettings.SaveCardSecure,
                                                                                          modelRequest);

            if (objsaveCardSecure.httpCode >= 200 && objsaveCardSecure.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objsaveCardSecure.objJson))
                {
                    objsaveCardSecure.data = JsonConvert.DeserializeObject<SaveCardSecureResponse>(objsaveCardSecure.objJson);

                    var lastFourEncrypted = this._appCryptographySecurityBussiness.Encrypted(modelRequest.card_pan.Substring(modelRequest.card_pan.Length - 4));
                    var expiryDateEncrypted = this._appCryptographySecurityBussiness.Encrypted(expiryDate);

                    var tokenizeCustomerCard = SetTokenizeCustomerCardDB(modelRequest, objsaveCardSecure, model.cognitoUserId, lastFourEncrypted, expiryDateEncrypted);
                    tokenizeCustomerCard = await this._aplicationRepository.InsertAsync(tokenizeCustomerCard);

                    Expression<Func<PWCustomerCard, bool>> ex = e => e.CognitoUserId == model.cognitoUserId;
                    var customerCard = await this._aplicationRepository.GetToListAsync(ex);


                    var objCustomerCard = customerCard.Where(x => x.CognitoUserId == model.cognitoUserId &&
                                                                  this._appCryptographySecurityBussiness.Decrypted(x.CardExpiration) == expiryDate &&
                                                                  this._appCryptographySecurityBussiness.Decrypted(x.CardLastFourNumber) == lastFour).FirstOrDefault();

                    var numCards = customerCard.Where(x => x.CognitoUserId == model.cognitoUserId && x.Enabled).Count();
                    var defaultCard = false;

                    PWCustomerCard pwCustomerCard = null;
                    if (objCustomerCard != null)
                    {
                        pwCustomerCard = SetPwCustomerCard(lastFourEncrypted, model.cognitoUserId, objCustomerCard.CreateDate, expiryDateEncrypted, tokenizeCustomerCard.PwResponseBank, tokenizeCustomerCard.PwResponseBrand, objsaveCardSecure.data.item.token, objsaveCardSecure.data.item.typePl, defaultCard, objCustomerCard.PwCustomerCardId);
                        await this._aplicationRepository.UpdateAsync(pwCustomerCard);
                    }
                    else
                    {
                        pwCustomerCard = SetPwCustomerCard(lastFourEncrypted, model.cognitoUserId, Utilities.TimeColombia(), expiryDateEncrypted, tokenizeCustomerCard.PwResponseBank, tokenizeCustomerCard.PwResponseBrand, objsaveCardSecure.data.item.token, objsaveCardSecure.data.item.typePl, defaultCard);
                        await this._aplicationRepository.InsertAsync(pwCustomerCard);
                    }
                }
                else
                    objsaveCardSecure.moreInformation = "Payments Way respondio OK, pero sin datos";

            }

            return objsaveCardSecure;
        }

        private PWSaveCardSecureResponseDto SetNotSaveCard(int httpCode,
                                                           bool statusRequest,
                                                           string moreInformation)
        {
            var tokenizeResponse = new PWSaveCardSecureResponseDto()
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation
            };

            return tokenizeResponse;
        }

        private PWSaveCardSecureResponseDto ValidateSaveCard(SaveCardSecureRequestDto model)
        {
            var containSpecialCharacter = Utilities.ContainOnlyLetter(model.card_holder.Replace(" ", ""));
            if (containSpecialCharacter)
                return SetNotSaveCard(422, false, "Las propiedades de nombres solo pueden contener letras");

            var containOnlyNumber = Utilities.ContainOnlyNumber(model.card_pan);
            if (containOnlyNumber)
                return SetNotSaveCard(422, false, "El numero de tarjeta solo debe contener numeros");


            if (!ValidateCard(model.card_pan))
                return SetNotSaveCard(422, false, "El numero de tarjeta no es válido");

            return null;
        }

        private static bool ValidateCard(string cardNumber)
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

            checkDigit = (10 - (sum % 10)) % 10;  // Asegura que sea 0-9

            return Char.GetNumericValue(cardNumber[^1]) == checkDigit;
        }

        private RestrictionAddCardRequestDto SetRestrinctionAddCardRequest(string cognitoUserId,
                                                                           string lastFourNumber,
                                                                           string expiryDate)
        {
            return new RestrictionAddCardRequestDto
            {
                cognitoUserId = cognitoUserId,
                card_last_four_number = lastFourNumber,
                card_expiry = expiryDate

            };
        }

        private PWTokenizeCustomerCard SetTokenizeCustomerCardDB(PWSaveCardSecureRequestDto req,
                                                                 PWSaveCardSecureResponseDto res,
                                                                 string cognitoUserId,
                                                                 string lastFourEncrypted,
                                                                 string expireEncrypted)
        {
            var tokenizeCustomerCard = new PWTokenizeCustomerCard()
            {
                CardHolder = req.card_holder,
                AuthorizeData = req.validate,
                PwResponseCustomerId = res.data.item.customerId,
                PwResponseTokenizeId = res.data.item.id,
                PwResponseToken = res.data.item.token,
                CognitoUserId = cognitoUserId,
                PwResponseBank = res.data.item.bank.Length > 50 ? res.data.item.bank.Substring(0, 50) : res.data.item.bank,
                PwResponseCountry = res.data.item.country,
                PwResponseBrand = res.data.item.brand,
                PwResponseTransactionId = req.idtransaction.ToString(),
                CardLastFourNumber = lastFourEncrypted,
                CardExpiration = expireEncrypted,
                SaveCardSecure = true
            };

            return tokenizeCustomerCard;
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
                CardType = cardType == "D" ? "Debito" : cardType == "C" ? "Credito" : cardType,
                DefaultCard = defaultCard,
                SaveCardSecure = true
            };

            return pwCustomerCard;
        }

        public string GetTerminalId(string moduleName)
        {
            return this._pwAuthSettings.TerminalIdCabify.ToString();
        }

    }
}
