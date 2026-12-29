namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public class BankCoAccountsTransfersVoidRequestDto
    {
        public DataAccountsTransfersVoidRequest data { get; set; }
    }
    public class RelationshipIdAccountsTransfersVoidRequest
    {
        public string relationshipId { get; set; }
    }

    public class DestinationAccountsTransfersVoidRequest
    {
        public string type { get; set; }
        public string number { get; set; }
    }

    public class TransactionAccountsTransfersVoidRequest
    {
        public string originalTrackingId { get; set; }
        public DateTime transactionDate { get; set; }
    }

    public class DataAccountsTransfersVoidRequest
    {
        public string trackingId { get; set; }
        public RelationshipIdAccountsTransfersVoidRequest identificationAccount { get; set; }
        public DestinationAccountsTransfersVoidRequest destinationAccount { get; set; }
        public TransactionAccountsTransfersVoidRequest transaction { get; set; }
    }
}
