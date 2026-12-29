using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.IBusiness
{
    public interface IMTCreateOnDemandQuotePaymentBusiness
    {
        Task<MTSendNotificationPaymentOnDemandResponseDto> CreateOnDemandQuotePaymentAsync(MTSendNotificationPaymentOnDemandRequestDto model);
    }
}
