using Vettica.Maas.App.MTParking.Dtos.Response;

namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface IRetrieveIdentifierCustomerBusiness
    {
        Task<RetrieveIdentifierCustomerResponseDto> RetrieveIdentifierCustomerBusinessAsync(string identifier = "");
    }
}
