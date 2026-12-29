using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface IRetrieveParkingCustomerActiveServiceBusiness
    {
        Task<RetrieveParkingCustomerActiveServiceAppResponseDto> RetrieveParkingCustomerActiveServiceBusinessAsync(string cognitoUserId);
    }
}
