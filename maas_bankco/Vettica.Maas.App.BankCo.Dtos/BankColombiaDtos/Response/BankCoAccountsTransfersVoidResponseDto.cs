namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoAccountsTransfersVoidResponseDto : CommonPropertyResponseDto
    {
        public MetaAccountsTransfersVoidResponse meta { get; set; }
        public DataAccountsTransfersVoidResponse data { get; set; }
    }

    public class MetaAccountsTransfersVoidResponse
    {
        public string _messageId { get; set; }
        public DateTime _requestDateTime { get; set; }
        public string _applicationId { get; set; }
    }

    public class DataAccountsTransfersVoidResponse
    {
        public bool voidedTransaction { get; set; }
    }
}
