using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWRestriction_AddCardBusiness : IPWRestriction_AddCardBusiness
    {
        private readonly EnvironmentVariables _environmentVariables;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;

        public PWRestriction_AddCardBusiness(EnvironmentVariables _environmentVariables,
                                        IAplicationRepository aplicationRepository,
                                        IAppCryptographySecurityBussiness appCryptographySecurityBussiness)
        {
            this._environmentVariables = _environmentVariables;
            this._aplicationRepository = aplicationRepository;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
        }
        public async Task<CommonPropertyResponseDto> RestrictionAddCardAsync(RestrictionAddCardRequestDto model)
        {
            //Insertamos nueva solicitud
            await RegisterRequestAttemptAsync(model);

            var recordRequestAdd = await GetTodayAddCardRecordsAsync();

            //Valida si el numero de solicitudes para agregar tarjetas por dia supera el limite establecido por cognotouserId
            var recordAddByCognito = recordRequestAdd.Where(x => x.CognitoUserId == model.cognitoUserId).ToList();
            if (recordAddByCognito.Count > this._environmentVariables.NumRestrictionRequestByCognitoUserIdDay)
                return SetResponse(false, 422, "Inusual numero de solicitudes  para cognitoUserId por dia - Actividad sospechosa");

            //Valida si el numero de solicitudes para agregar tarjetas por dia supera el limite establecido por tarjeta
            var recordAddByCard = recordRequestAdd.Where(x => this._appCryptographySecurityBussiness.Decrypted(x.CardExpiration) == model.card_expiry &&
                                                              this._appCryptographySecurityBussiness.Decrypted(x.CardLastFourNumber) == model.card_last_four_number)
                                                  .ToList();
            if (recordAddByCard.Count > this._environmentVariables.NumRestrictionRequestByCardDay)
                return SetResponse(false, 422, "Inusual numero de solicitudes para tarjeta por dia - Actividad sospechosa");

            //Obtener tarjetas activas de la tabla PWCustomerCard 
            var customerCard = await GetEnabledCustomerCardsAsync();

            //Obtener el numero de cuentas a las cuales esta vinculada la tarjeta
            var lstDistinctTokens = customerCard.Where(x => this._appCryptographySecurityBussiness.Decrypted(x.CardExpiration) == model.card_expiry &&
                                                            this._appCryptographySecurityBussiness.Decrypted(x.CardLastFourNumber) == model.card_last_four_number)
                                                .Select(c => c.PwResponseToken)
                                                .Distinct()
                                                .ToList();

            if (lstDistinctTokens.Count >= this._environmentVariables.NumRestrictionAccountCard)
                return SetResponse(false, 422, "La tarjeta supera el numero de restriccion para cuentas vinculadas");

            //Obtener taerjetas activas por usuario
            var lstCustomerCards = customerCard.Where(e => e.CognitoUserId == model.cognitoUserId).ToList();

            if (string.IsNullOrEmpty(model.typePl))
            {
                return SetResponse(false, 422, "El tipo de tarjeta no puede ser vacio");
            }
            else if (model.typePl.ToLower() != "credito" && model.typePl.ToLower() != "debito")
            {
                return SetResponse(false, 422, "El tipo de tarjeta es invalido, debe ser credito o debito");
            }
            //Valida el numero total de tarjetas vinculadas  tipo credito
            else if (model.typePl.ToLower() == "credito")
            {
                var lstCustomerCardsCredit = lstCustomerCards.Where(e => e.CardType == "Credito").ToList();
                if (lstCustomerCardsCredit.Count >= this._environmentVariables.NumRestrictionTotalTDC)
                    return SetResponse(false, 422, "El usuario supera la restriccion de numero de tarjetas de credito vinculadas");
            }
            //Valida el numero total de tarjetas vinculadas  tipo debito
            else if (model.typePl.ToLower() == "debito")
            {
                var lstCustomerCardsDebit = lstCustomerCards.Where(e => e.CardType == "Debito").ToList();
                if (lstCustomerCardsDebit.Count >= this._environmentVariables.NumRestrictionTotalTDD)
                    return SetResponse(false, 422, "El usuario supera la restriccion de numero de tarjetas de debito vinculadas");
            }

            //Valida el numero total de tarjetas vinculadas 
            if (lstCustomerCards.Count >= this._environmentVariables.NumRestrictionTotalCard)
                return SetResponse(false, 422, "El usuario supera la restriccion de numero de tarjetas vinculadas");


            var currentDate = DateTime.Now.Date;
            //Obtener el numero de tarjetas agregadas por el usuario en el dia
            var lstCardAddToday = customerCard.Where(e => e.CognitoUserId == model.cognitoUserId &&
                                                          e.CreateDate.Date == currentDate).ToList();

            //Validamos el numero de tarjetas agregadas por el usuario en el dia
            if (lstCardAddToday.Count >= this._environmentVariables.NumRestrictionAddCardDay)
                return SetResponse(false, 422, "El usuario supera la restriccion para agregar tarjetas por dia");

            return SetResponse(true, 200, "Validacion de restricciones exitosa");
        }


        private CommonPropertyResponseDto SetResponse(bool statusRequest,
                                                      int httpCode,
                                                      string moreInformation = "",
                                                      string httpMessage = "")
        {
            var response = new CommonPropertyResponseDto()
            {
                statusRequest = statusRequest,
                httpCode = httpCode,
                moreInformation = moreInformation,
                httpMessage = httpMessage
            };

            return response;
        }
        private async Task RegisterRequestAttemptAsync(RestrictionAddCardRequestDto model)
        {
            var restrictionAddCard = new PWRestrictionAddCard
            {
                CardLastFourNumber = _appCryptographySecurityBussiness.Encrypted(model.card_last_four_number),
                CardExpiration = _appCryptographySecurityBussiness.Encrypted(model.card_expiry),
                CognitoUserId = model.cognitoUserId,
                CreateDate = DateTime.Now
            };
            await _aplicationRepository.InsertAsync(restrictionAddCard);
        }

        private async Task<List<PWRestrictionAddCard>> GetTodayAddCardRecordsAsync()
        {
            Expression<Func<PWRestrictionAddCard, bool>> x = e => e.CreateDate.Date == DateTime.Now.Date;
            var recordRequestAdd = await this._aplicationRepository.GetToListAsync(x);

            return recordRequestAdd;
        }

        private async Task<List<PWCustomerCard>> GetEnabledCustomerCardsAsync()
        {
            Expression<Func<PWCustomerCard, bool>> ex = e => e.Enabled == true;
            var customerCard = await this._aplicationRepository.GetToListAsync(ex);
            return customerCard;
        }

    }
}




