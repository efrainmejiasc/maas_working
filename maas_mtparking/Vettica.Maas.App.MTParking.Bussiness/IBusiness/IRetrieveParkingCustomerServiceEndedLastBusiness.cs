using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface IRetrieveParkingCustomerServiceEndedLastBusiness
    {
        Task<RetrieveParkingCustomerServiceEndedLastAppResponseDto> RetrieveParkingCustomerServiceEndedLastBusinessAsync(string cognitoUserId);
    }
}
