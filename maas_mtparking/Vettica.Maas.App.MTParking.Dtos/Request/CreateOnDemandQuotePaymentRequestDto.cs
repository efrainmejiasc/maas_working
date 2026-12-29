namespace Vettica.Maas.App.MTParking.Dtos.Request
{
    public class CreateOnDemandQuotePaymentRequestDto
    {
        public string issuanceTime { get; set; }
        public string customerId { get; set; }
        public PaymentOnDemandQuoteRequest payment { get; set; }

    }

    public class PaymentOnDemandQuoteRequest
    {
        public string transactionId { get; set; }
        public string currency { get; set; }
        public bool taxIncluded { get; set; }
        public List<PaymentLineOnDemandQuotePaymentRequest> paymentLine { get; set; }
    }

    public class PaymentLineOnDemandQuotePaymentRequest
    {
        public string type { get; set; }
        public double amount { get; set; }
    }

}
