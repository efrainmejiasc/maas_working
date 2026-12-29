using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    public class MTCreateOnDemandQuotePaymentResponseDto : CommonPropertyResponseDto
    {
        public CreateOnDemanQuotePaymentResponse data { get; set; }
    }

    public class CreateOnDemanQuotePaymentResponse
    {
        public string paymentId { get; set; }
    }
}
