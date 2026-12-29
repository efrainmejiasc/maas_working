using Newtonsoft.Json;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class GetPlaceBusiness : IGetPlaceBusiness
    {
        private readonly MTEndPointUrlSettings _mtEndPointUrlSettings;
        private readonly IMTHttpRequestService _mtHttpRequestService;

        public GetPlaceBusiness(IMTHttpRequestService mtHttpRequestService,
                                MTEndPointUrlSettings mtEndPointUrlSettings)
        {
            this._mtHttpRequestService = mtHttpRequestService;
            this._mtEndPointUrlSettings = mtEndPointUrlSettings;
        }

        public async Task<RetrievePlaceResponseDto> GetPlaceBusinessAsync()
        {
            var url = this._mtEndPointUrlSettings.UrlBase + this._mtEndPointUrlSettings.GetPlace;

            var objRetrievePlace = await this._mtHttpRequestService.GetHttpRequestApiParking<RetrievePlaceResponseDto>(url);

            if (objRetrievePlace.httpCode >= 200 && objRetrievePlace.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objRetrievePlace.objJson))
                    objRetrievePlace.data = JsonConvert.DeserializeObject<RetrievePlaceResponse>(objRetrievePlace.objJson);
                else
                    objRetrievePlace.moreInformation = "Mitte respondio OK, pero sin datos";
            }

            return objRetrievePlace;
        }
    }
}
