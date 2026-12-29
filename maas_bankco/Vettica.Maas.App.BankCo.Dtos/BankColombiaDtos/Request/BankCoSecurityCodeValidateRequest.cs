using Newtonsoft.Json;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public partial class BankCoSecurityCodeValidateRequest
    {
        [JsonProperty("data")]
        public BankCoSecurityCodeValidateRequestData Data { get; set; }
    }

    public partial class BankCoSecurityCodeValidateRequestData
    {
        [JsonProperty("customer")]
        public Customer Customer { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("securityCode")]
        public string SecurityCode { get; set; }
    }
}
