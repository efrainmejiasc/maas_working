namespace Vettica.Maas.App.MTParking.Dtos.Response
{
    public class RetrievePaymentCheckResponseDto : CommonPropertyResponseDto
    {
        public RetrievePaymentCheckResponse data { get; set; }
    }

    public class RetrievePaymentCheckResponse
    {
        public string assignedRightId { get; set; }
        public string placeId { get; set; }
        public string issuerId { get; set; }
        public string rightId { get; set; }
        public string rightCategory { get; set; }
        public string right { get; set; }
        public List<CredentialPaymentCheckResponse> credentials { get; set; }
        public List<SegmentPaymentCheckResponse> segments { get; set; }
        public List<PaymentPaymentCheckResponse> payments { get; set; }
        public List<object> plannedUses { get; set; }
    }

    public class CredentialPaymentCheckResponse
    {
        public string localIdentifier { get; set; }
        public string type { get; set; }
    }

    public class InvoicePaymentCheckResponse
    {
        public string invoiceSystem { get; set; }
        public string invoiceNumber { get; set; }
        public string invoiceCode { get; set; }
        public string qrCode { get; set; }
    }

    public class PaymentPaymentCheckResponse
    {
        public string paymentId { get; set; }
        public string issuerId { get; set; }
        public object plannedUseId { get; set; }
        public DateTime dateCollected { get; set; }
        public string type { get; set; }
        public DateTime startPeriodCovered { get; set; }
        public DateTime endPeriodCovered { get; set; }
        public string transactionId { get; set; }
        public string status { get; set; }
        public bool taxIncluded { get; set; }
        public List<PaymentLinePaymentCheckResponse> paymentLine { get; set; }
        public List<object> paymentRefund { get; set; }
        public InvoicePaymentCheckResponse invoice { get; set; }
    }

    public class PaymentLinePaymentCheckResponse
    {
        public string type { get; set; }
        public object code { get; set; }
        public int amount { get; set; }
    }


    public class SegmentPaymentCheckResponse
    {
        public string segmentId { get; set; }
        public DateTime actualStart { get; set; }
        public DateTime actualEnd { get; set; }
        public string sessionId { get; set; }
        public string assignedRightId { get; set; }
    }
}
