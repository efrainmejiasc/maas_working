using Newtonsoft.Json;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoTransfersBetweenAccountsResponseDto : CommonPropertyResponseDto
    {
        public MetaTransfersBetweenAccountsResponse meta { get; set; }
        public DataTransfersBetweenAccountsResponse data { get; set; }
        public string trackingIdBanco { get; set; }
    }

    public class MetaTransfersBetweenAccountsResponse
    {
        public string _messageId { get; set; }
        public DateTime _requestDateTime { get; set; }
        public string _applicationId { get; set; }
    }

    public class TransactionTransfersBetweenAccountsResponse
    {
        public DateTime transactionDate { get; set; }
        public string amount { get; set; }
    }

    public class ThirdpartyTransactionDetailTransfersBetweenAccountsResponse
    {
        public TransactionTransfersBetweenAccountsResponse transaction { get; set; }
    }

    public class DataTransfersBetweenAccountsResponse
    {
        public ThirdpartyTransactionDetailTransfersBetweenAccountsResponse thirdpartyTransactionDetail { get; set; }
    }
}
