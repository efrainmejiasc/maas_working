using Newtonsoft.Json;

namespace Vettica.Maas.App.BankCo.Dtos.Application.Request.BankCoUserWallet
{
    public class PostSuccessEventCounterRequest
    {
        [JsonProperty("eventName")]
        public string EventName { get; set; }
    }
}