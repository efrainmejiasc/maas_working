using Vettica.Maas.App.MTParking.Dtos.Response;

namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface IGetPlaceBusiness
    {
        Task<RetrievePlaceResponseDto> GetPlaceBusinessAsync();
    }
}
