using Newtonsoft.Json;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class GetPlaceByIdBusiness : IGetPlaceByIdBusiness
    {
        private readonly MTEndPointUrlSettings _mtEndPointUrlSettings;
        private readonly IMTHttpRequestService _mtHttpRequestService;


        public GetPlaceByIdBusiness(IMTHttpRequestService mtHttpRequestService,
                                    MTEndPointUrlSettings mtEndPointUrlSettings)
        {
            this._mtHttpRequestService = mtHttpRequestService;
            this._mtEndPointUrlSettings = mtEndPointUrlSettings;
        }

        public async Task<RetrievePlaceByIdResponseDto> GetPlaceByIdBusinessAsync(string placeId)
        {
            var url = string.Format(this._mtEndPointUrlSettings.UrlBase + this._mtEndPointUrlSettings.GetPlaceById, placeId);

            var objRetrievePlace = await this._mtHttpRequestService.GetHttpRequestApiParking<RetrievePlaceByIdResponseDto>(url);

            if (objRetrievePlace.httpCode >= 200 && objRetrievePlace.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objRetrievePlace.objJson))
                    objRetrievePlace.data = JsonConvert.DeserializeObject<RetrievePlaceByIdResponse>(objRetrievePlace.objJson);
                else
                    objRetrievePlace.moreInformation = "Mitte respondio OK, pero sin datos";
            }

            return objRetrievePlace;
        }
    }
}
