using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;


namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    public class ReverseTransactionResponseDto : CommonPropertyResponseDto
    {
        public ReverseTransactionResponseApp data { get; set; }
    }

    public class ReverseTransactionResponseApp
    {
        public string message { get; set; }
        public int code { get; set; }
        public string validation_hash { get; set; }
    }
}
