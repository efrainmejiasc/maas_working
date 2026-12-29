using Vettica.Maas.App.MTParking.Dtos.Response;

namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface IRetrievePaymentCheckBusiness
    {
        Task<RetrievePaymentCheckResponseDto> RetrievePaymentCheckBusinessAsync(string assignedRightId);
    }
}
