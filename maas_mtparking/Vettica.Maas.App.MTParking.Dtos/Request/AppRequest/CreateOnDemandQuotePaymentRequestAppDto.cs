namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    public class CreateOnDemandQuotePaymentRequestAppDto : CommonPropertyRequestAppDto
    {
        public string sessionId { get; set; }
        public string placeId { get; set; }
        public string quoteId { get; set; }
        public string issuanceTime { get; set; }
        public string externalId { get; set; }
        public string customerId { get; set; }
        public PaymentOnDemandQuoteRequest payment { get; set; }
        public CredentialOnDemandQuotePaymentRequest credentials { get; set; }
    }

    public class CredentialOnDemandQuotePaymentRequest
    {
        public string type { get; set; }
        public string localIdentifier { get; set; }
    }
}
