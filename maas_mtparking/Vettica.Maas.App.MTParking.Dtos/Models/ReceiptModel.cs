namespace Vettica.Maas.App.MTParking.Dtos.Models
{
    public class ReceiptModel
    {
        public string quoteId { get; set; }
        public string issuanceTime { get; set; }
        public string transactionId { get; set; }
        public string localIdentifier { get; set; }
        public string typeIdentifier { get; set; }
        public bool taxIncluded { get; set; }
        public double baseAmount { get; set; }
        public double surchargeAmount { get; set; }
        public string customerId { get; set; }
    }
}
