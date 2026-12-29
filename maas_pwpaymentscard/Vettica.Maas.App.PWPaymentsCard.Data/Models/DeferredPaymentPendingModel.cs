namespace Vettica.Maas.App.PWPaymentsCard.Data.Models
{
    public class DeferredPaymentPendingModel
    {
        public string TransactionId { get; set; }
        public decimal Amount { get; set; }
        public string MaasAppId { get; set; }
        public int PwCustomerCardId { get; set; }
        public string ModuleName { get; set; }
    }
}
