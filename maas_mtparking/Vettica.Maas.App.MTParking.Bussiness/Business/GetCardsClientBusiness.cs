using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class GetCardsClientBusiness : IGetCardsClientBusiness
    {
        private readonly IMaasHttpRequestService _maasHttpRequestService;
        private readonly OrchestratorEndPointUrlSettings _orchestratorEndPoinUrlSettings;
        public GetCardsClientBusiness(IMaasHttpRequestService maasHttpRequestService,
                                      OrchestratorEndPointUrlSettings orchestratorEndPoinUrlSettings)
        {
           this._maasHttpRequestService = maasHttpRequestService;
           this._orchestratorEndPoinUrlSettings = orchestratorEndPoinUrlSettings;
        }


        public async Task<CustomerCardResponse> GetCardsClientBusinessAsync(string cognitoUserId,string cardType)
        {
            var url = this._orchestratorEndPoinUrlSettings.UrlBase + string.Format(this._orchestratorEndPoinUrlSettings.RetrieveCardClient,cognitoUserId,cardType);
            var response = await this._maasHttpRequestService.Get<RetrieveCardClientModuleResponseDto>(url);
            if (response.httpCode == 200)
               return GetCardByConditions(response.data, "Parking");
            
            return null;
        }

        #region METODOS_PRIVADOS
        public static CustomerCardResponse GetCardByConditions(List<CustomerCardResponse> cards, string moduleName)
        {
            if (cards == null || cards.Count == 0)
                return null;

            // Caso 1: Si sólo hay una tarjeta y es de tipo 'Credito', devolverla directamente
            if (cards.Count == 1 && IsCreditCard(cards[0]))
                return cards[0];

            // 2a: Buscar la primera tarjeta que tenga el módulo dado con ModuleName = "parking"
            var cardWithModule = FindCardWithModule(cards, moduleName);
            if (cardWithModule != null)
                return cardWithModule;

            // 2b: Si todas las tarjetas no tienen módulos, retornar la tarjeta con la fecha de creación más reciente
            var cardWithoutModules = cards.Where(c => c.modules == null || c.modules.Count == 0).ToList();
            if (cardWithoutModules.Count == cards.Count) // Todas las tarjetas no tienen módulos
                return GetMostRecentCard(cards);

            return null;
        }

        private static bool IsCreditCard(CustomerCardResponse card)
        {
            return !string.IsNullOrEmpty(card.cardType) &&
                   card.cardType.Equals("Credito", StringComparison.OrdinalIgnoreCase);
        }

        private static CustomerCardResponse FindCardWithModule(List<CustomerCardResponse> cards, string moduleName)
        {
            return cards.FirstOrDefault(card =>
                card.modules != null &&
                card.modules.Any(module =>
                    !string.IsNullOrEmpty(module.moduleName) &&
                    module.moduleName.Equals(moduleName, StringComparison.OrdinalIgnoreCase)));
        }

        private static CustomerCardResponse GetMostRecentCard(List<CustomerCardResponse> cards)
        {
            return cards.OrderByDescending(card => card.createDate).FirstOrDefault(x => x.cardType == "Credito");
        }
        #endregion

    }
}
