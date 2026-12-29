using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    public class CardParkingOnDemandQuotePaymentResponseDto : CommonPropertyResponseDto
    {
        public string maasAppId { get; set; }
        public string order_uuid { get; set; }
    }
}
