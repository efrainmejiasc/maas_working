namespace Vettica.Maas.App.MTParking.Dtos.Response
{
    public class CreateOnDemandPaymentResponseDto : CommonPropertyResponseDto
    {
        public CreateOnDemanPaymentResponse data { get; set; }
    }

    public class CreateOnDemanPaymentResponse
    {
        public string paymentId { get; set; }
    }
}
