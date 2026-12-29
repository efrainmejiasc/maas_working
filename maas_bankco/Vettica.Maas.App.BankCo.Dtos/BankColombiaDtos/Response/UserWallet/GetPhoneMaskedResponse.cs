
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response.UserWallet
{
    public class GetPhoneMaskedResponse
    {
        [JsonProperty("data")]
        public GetPhoneMaskedResponseData Data { get; set; }
    }
    public class GetPhoneMaskedResponseData
    {
        [JsonProperty("phoneMasked")]
        public string PhoneMasked { get; set; }
    }
}