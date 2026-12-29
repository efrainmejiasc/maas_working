namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoWalletInformationResponseDto : CommonPropertyResponseDto
    {
        public DataWalletInformationResponse data { get; set; }
        public MetaWalletInformationResponse meta { get; set; }
    }

    public class BalanceWalletInformationResponse
    {
        public decimal available { get; set; }
    }

    public class DataWalletInformationResponse
    {
        public ProductWalletInformationResponse product { get; set; }
    }

    public class MetaWalletInformationResponse
    {
        public DateTime _requestDateTime { get; set; }
        public string _applicationId { get; set; }
        public string _messageId { get; set; }
    }

    public class ProductWalletInformationResponse
    {
        public BalanceWalletInformationResponse balance { get; set; }

    }
}