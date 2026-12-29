using Newtonsoft.Json;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoCIPrepareTransactionResponseDto : CommonPropertyResponseDto
    {
        public MetaCIPrepareTransactioResponse meta { get; set; }
        public DataCIPrepareTransactioResponse data { get; set; }
    }
    public class MetaCIPrepareTransactioResponse
    {
        public string _messageId { get; set; }
        public DateTime _requestDateTime { get; set; }
        public string _applicationId { get; set; }
    }

    public class DataCIPrepareTransactioResponse
    {
        public OperationCIPrepareTransactioResponse operation { get; set; }

        [JsonProperty("requestQualification")]
        public bool RequestQualification { get; set; }
    }

    public class OperationCIPrepareTransactioResponse
    {
        public string identifierRecordPrepared { get; set; }
        public string operationStatus { get; set; }  // "enum": [ "Pending", "Rejected","Approved","Declined"]
        public string detailsOperationStatus { get; set; }
        public DateTime dateTimeRecord { get; set; }
        public string payment_url { get; set; }

    }
    public enum OperationStatus
    {
        Pending = 0,
        Rejected = 1,
        Approved = 2,
        Declined = 3
    }
}
