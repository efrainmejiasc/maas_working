using Vettica.Maas.App.MTParking.Dtos.Response;

namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface IGetPlaceByIdBusiness
    {
        Task<RetrievePlaceByIdResponseDto> GetPlaceByIdBusinessAsync(string placeId);
    }
}
