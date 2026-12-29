using Newtonsoft.Json;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request
{
    public class GetPhoneMaskedBankCoUserWalletRequest
    {
        [JsonProperty("documentType")]
        public string DocumentType { get; set; }

        [JsonProperty("documentNumber")]
        public string DocumentNumber { get; set; }
    }
}
