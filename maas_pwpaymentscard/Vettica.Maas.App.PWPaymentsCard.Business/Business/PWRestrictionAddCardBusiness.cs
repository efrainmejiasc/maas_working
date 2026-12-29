using AutoMapper;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWRestrictionAddCardBusiness : IPWRestrictionAddCardBusiness
    {
        private readonly IMapper _mapper;
        private readonly EnvironmentVariables _environmentVariables;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IRestrictionAddCardRepository _restrictionAddCardRepository;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;

        public PWRestrictionAddCardBusiness(EnvironmentVariables _environmentVariables,
                                             IAplicationRepository aplicationRepository,
                                             IRestrictionAddCardRepository restrictionAddCardRepository,
                                             IAppCryptographySecurityBussiness appCryptographySecurityBussiness,
                                             IMapper mapper)
        {
            this._mapper = mapper;
            this._environmentVariables = _environmentVariables;
            this._aplicationRepository = aplicationRepository;
            this._restrictionAddCardRepository = restrictionAddCardRepository;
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
                                                .GroupBy(x => new { x.CognitoUserId, x.PwResponseToken })
                                                .Select(g => g.Key.CognitoUserId)
                                                .Distinct()
                                                .ToList();

            if (lstDistinctTokens.Count >= this._environmentVariables.NumRestrictionAccountCard)
                return SetResponse(false, 422, "La tarjeta supera el numero de restriccion para cuentas vinculadas");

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
