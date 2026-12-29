using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;

namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface ICreateOnDemandQuotePaymentBusiness
    {
        Task<CreateOnDemandQuotePaymentResponseDto> CreateOnDemandQuotePaymentAsync(CreateOnDemandQuotePaymentRequestAppDto model);
    }
}
