namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class CardVerificationPayRequestDto
    {
        public string cognitoUserId { get; set; }

        public string reference { get; set; }

        public string description { get; set; }

        public string dynamic_descriptor { get; set; }

        public string ip { get; set; }

        public int pwCustomerCardId { get; set; }

        public string moduleName { get; set; }
    }
}
