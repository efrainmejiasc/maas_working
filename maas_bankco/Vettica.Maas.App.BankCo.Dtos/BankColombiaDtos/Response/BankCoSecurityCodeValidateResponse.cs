using Newtonsoft.Json;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoSecurityCodeValidateResponse : CommonPropertyResponseDto
    {
        [JsonProperty("data")]
        public BankCoSecurityCodeValidateResponseData Data { get; set; }

        [JsonProperty("meta")]
        public BankCoSecurityCodeValidateResponseMeta Meta { get; set; }
    }

    public partial class BankCoSecurityCodeValidateResponseData
    {
        [JsonProperty("codeConfirmation")]
        public BankCoSecurityCodeValidateCodeConfirmation CodeConfirmation { get; set; }
    }

    public partial class BankCoSecurityCodeValidateCodeConfirmation
    {
        [JsonProperty("confirmId")]
        public string ConfirmId { get; set; }
    }

    public partial class BankCoSecurityCodeValidateResponseMeta
    {
        public Guid _messageId { get; set; }
        public DateTimeOffset _requestDateTime { get; set; }
        public string _applicationId { get; set; }
    }
}
