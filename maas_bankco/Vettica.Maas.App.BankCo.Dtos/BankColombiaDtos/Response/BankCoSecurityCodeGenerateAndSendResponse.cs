using Newtonsoft.Json;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoSecurityCodeGenerateAndSendResponse : CommonPropertyResponseDto
    {
        [JsonProperty("meta")]
        public BankCoSecurityCodeGenerateAndSendResponseMeta Meta { get; set; }

        [JsonProperty("data")]
        public BankCoSecurityCodeGenerateAndSendResponseData Data { get; set; }
    }

    public partial class BankCoSecurityCodeGenerateAndSendResponseData
    {
        [JsonProperty("codeInformation")]
        public BankCoSecurityCodeGenerateAndSendResponseCodeInformation CodeInformation { get; set; }

        /// <summary>
        /// identificador de transacción para realizar validación
        /// </summary>
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }
    }

    public partial class BankCoSecurityCodeGenerateAndSendResponseCodeInformation
    {
        [JsonProperty("expirationDate")]
        public DateTimeOffset ExpirationDate { get; set; }
    }

    public partial class BankCoSecurityCodeGenerateAndSendResponseMeta
    {
        public Guid _messageId { get; set; }
        public DateTimeOffset _requestDateTime { get; set; }
        public string _applicationId { get; set; }
    }
}
