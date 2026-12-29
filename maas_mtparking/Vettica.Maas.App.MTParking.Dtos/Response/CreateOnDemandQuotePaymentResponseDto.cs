namespace Vettica.Maas.App.MTParking.Dtos.Response
{
    public class CreateOnDemandQuotePaymentResponseDto : CommonPropertyResponseDto
    {
        public CreateOnDemanQuotePaymentResponse data { get; set; }
    }

    public class CreateOnDemanQuotePaymentResponse
    {
        public string paymentId { get; set; }
    }
}
