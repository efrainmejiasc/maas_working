using Newtonsoft.Json;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoCOGenerateCodeResponseDto : CommonPropertyResponseDto
    {
        [JsonProperty("meta")]
        public BankCoCOGenerateCodeResponseMeta Meta { get; set; }

        [JsonProperty("data")]
        public BankCoCOGenerateCodeResponseData Data { get; set; }
    }
    public partial class BankCoCOGenerateCodeResponseData
    {
        [JsonProperty("codeInformation")]
        public CodeInformation CodeInformation { get; set; }
    }

    public partial class CodeInformation
    {
        [JsonProperty("expirationDate")]
        public DateTime ExpirationDate { get; set; }

        [JsonProperty("securityCode")]
        public string SecurityCode { get; set; }
    }

    public partial class BankCoCOGenerateCodeResponseMeta
    {
        [JsonProperty("_messageId")]
        public string MessageId { get; set; }

        [JsonProperty("_requestDateTime")]
        public DateTime RequestDateTime { get; set; }

        [JsonProperty("_applicationId")]
        public string ApplicationId { get; set; }
    }
}
