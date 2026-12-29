using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{

    public class CardVerificationPayResponseDto : CommonPropertyResponseDto
    {
        public DetailsCardVerificationPayResponse data { get; set; }
    }
    public class DetailsCardVerificationPayResponse
    {
        public string? cardType { get; set; }
    }
}
