namespace Vettica.Maas.App.PWPaymentsCard.Business.Models
{
    public class ReceiptModel
    {
        public string quoteId { get; set; }
        public string issuanceTime { get; set; }
        public string transactionId { get; set; }
        public string localIdentifier { get; set; }
        public string typeIdentifier { get; set; }
        public bool taxIncluded { get; set; }
        public decimal baseAmount { get; set; }
        public decimal surchargeAmount { get; set; }
        public string customerId { get; set; }
    }
}
