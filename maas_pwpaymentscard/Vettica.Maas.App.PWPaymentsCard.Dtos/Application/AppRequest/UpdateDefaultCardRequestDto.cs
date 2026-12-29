namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class UpdateDefaultCardRequestDto
    {
        public string cognitoUserId { get; set; }
        public int pwCustomerCardId { get; set; }
        public int modulePaymentMethodCardId { get; set; }
    }
}
