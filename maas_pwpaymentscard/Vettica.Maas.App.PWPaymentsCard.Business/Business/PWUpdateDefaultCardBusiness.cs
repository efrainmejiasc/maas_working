using AutoMapper;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWUpdateDefaultCardBusiness : IPWUpdateDefaultCardBusiness
    {
        private readonly IMapper _mapper;
        private readonly IAplicationRepository _aplicationRepository;

        public PWUpdateDefaultCardBusiness(IMapper mapper,
                                           IAplicationRepository aplicationRepository)
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<UpdateDefaultCardResponseDto> UpdateDefaultCardBusinessAsync(UpdateDefaultCardRequestDto model)
        {
            Expression<Func<UserMaasApp, bool>> x = e => e.CognitoUserId == Guid.Parse(model.cognitoUserId) &&
                                                         e.IsEnable;
            var user = await this._aplicationRepository.GetFirstOrDefaultAsync(x);
            if (user == null)
                return SetResponse(404, false, "Usuario no existe en UserMaasApp");

            Expression<Func<ModulePaymentMethodCard, bool>> ez = e => e.ModulePaymentMethodCardId == model.modulePaymentMethodCardId && e.Enabled;
            var modulePaymentMethodCard = await this._aplicationRepository.GetFirstOrDefaultAsync(ez);
            if (modulePaymentMethodCard == null)
                return SetResponse(404, false, "Método de pago no existe en ModulePaymentMethodCard - Id: " + model.modulePaymentMethodCardId.ToString());

            Expression<Func<PWCustomerCard, bool>> ex = e => e.CognitoUserId == model.cognitoUserId &&
                                                        e.PwCustomerCardId == model.pwCustomerCardId &&
                                                        e.Enabled;

            var customerCard = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            if (customerCard == null)
                return SetResponse(404, false, "Tarjeta no existe en  PWCustomerCard - Id: " + model.pwCustomerCardId.ToString());

            var existsCard = false;
            Expression<Func<ModulePaymentMethodUserCard, bool>> en = e => e.CognitoUserId == model.cognitoUserId &&
                                                                          e.ModulePaymentMethodCardId == model.modulePaymentMethodCardId;
            var lstMethodUserCards = await this._aplicationRepository.GetToListAsync(en);
            foreach (var item in lstMethodUserCards)
            {
                item.Enabled = item.PwCustomerCardId == model.pwCustomerCardId;
                if (item.Enabled)
                    existsCard = true;
            }

            if (lstMethodUserCards.Any())
                await this._aplicationRepository.UpdateAsync(lstMethodUserCards);

            if (!existsCard)
                await this._aplicationRepository.InsertAsync(SetNewCard(model));

            return SetResponse(200, true, "Actualizacion exitosa");
        }

        #region METODOS_PRIVADOS
        private UpdateDefaultCardResponseDto SetResponse(int httpCode, bool statusRequest, string moreInformation)
        {
            return new UpdateDefaultCardResponseDto
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation
            };
        }

        private ModulePaymentMethodUserCard SetNewCard(UpdateDefaultCardRequestDto model)
        {
            return new ModulePaymentMethodUserCard
            {
                CognitoUserId = model.cognitoUserId,
                PwCustomerCardId = model.pwCustomerCardId,
                ModulePaymentMethodCardId = model.modulePaymentMethodCardId,
                Enabled = true
            };
        }

        #endregion
    }
}
