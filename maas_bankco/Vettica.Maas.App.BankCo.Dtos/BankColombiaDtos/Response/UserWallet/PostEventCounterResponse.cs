
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response.UserWallet
{
    public class PostEventCounterResponse
    {
        [JsonProperty("data")]
        public PostEventCounterResponseData Data { get; set; }
    }
    public class PostEventCounterResponseData
    {
        public Guid CognitoUserId { get; set; }
        public string EventName { get; set; }
        public int Counter { get; set; }
        public DateTime LastUpdateDate { get; set; }
    }
}