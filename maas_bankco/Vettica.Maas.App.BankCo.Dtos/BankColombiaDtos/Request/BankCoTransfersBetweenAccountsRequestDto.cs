namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public class BankCoTransfersBetweenAccountsRequestDto
    {
        public DataTransferBetweenAccountsRequest data { get; set; }
    }

    public class DataTransferBetweenAccountsRequest
    {
        public CustomerTransferBetweenAccountsRequest customer { get; set; }
        public TransactionTransferBetweenAccountsRequest transaction { get; set; }
        public ThirdpartyDestinationAccountTransferBetweenAccountsRequest thirdpartyDestinationAccount { get; set; }
    }

    public class CustomerTransferBetweenAccountsRequest
    {
        public IdentificationTransferBetweenAccountsRequest identification { get; set; }
    }

    public class IdentificationTransferBetweenAccountsRequest
    {
        public string relationshipId { get; set; }
    }

    public class TransactionTransferBetweenAccountsRequest
    {
        public string user { get; set; }
        public string trackingId { get; set; }
        public string key { get; set; }
        public string amount { get; set; }
        public string reference1 { get; set; }
        public string transactionDate { get; set; }
    }

    public class ThirdpartyDestinationAccountTransferBetweenAccountsRequest
    {
        public AccountTransferBetweenAccountsRequest account { get; set; }
        public IdentificationAccountTransferBetweenAccountsRequest identification { get; set; }
    }

    public class AccountTransferBetweenAccountsRequest
    {
        public string type { get; set; }
        public string number { get; set; }
    }

    public class IdentificationAccountTransferBetweenAccountsRequest
    {
        public string type { get; set; }
        public string number { get; set; }
    }
}
