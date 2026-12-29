namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class MTCreateOnDemandQuotePaymentRequestAppDto
    {
        public string cognitoUserId { get; set; }
        public string placeId { get; set; }
        public string quoteId { get; set; }
        public string issuanceTime { get; set; }
        public string customerId { get; set; }
        public string externalId { get; set; }
        public string sessionId { get; set; }
        public PaymentOnDemandQuoteRequest payment { get; set; }
        public CredentialOnDemandQuotePaymentRequest credentials { get; set; }
    }

    public class PaymentOnDemandQuoteRequest
    {
        public string transactionId { get; set; }
        public string currency { get; set; }
        public string receipt { get; set; }
        public bool taxIncluded { get; set; }
        public List<PaymentLineOnDemandQuoteRequest> paymentLine { get; set; }
    }
    public class PaymentLineOnDemandQuoteRequest
    {
        public string type { get; set; }
        public decimal amount { get; set; }
    }

    public class CredentialOnDemandQuotePaymentRequest
    {
        public string type { get; set; }
        public string localIdentifier { get; set; }
    }

}
