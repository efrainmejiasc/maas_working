using System.Text.Json.Serialization;


namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class CreateOrderTcClientRequestDto
    {
        public string cognitoUserId { get; set; }
        public string url_ok { get; set; }
        public string url_ko { get; set; }
        public string description { get; set; }
        public string reference { get; set; }
        public string dynamic_descriptor { get; set; }
        public string moduleName { get; set; }

        [JsonIgnore]
        public int form_id { get; set; }
        [JsonIgnore]
        public int terminal_id { get; set; }
        public ExtraDataCreateOrderTcClientRequestApp extra_data { get; set; }
    }

    public class ExtraDataCreateOrderTcClientRequestApp
    {
        public PaymentCreateOrderTcClientRequestApp payment { get; set; }
    }

    public class PaymentCreateOrderTcClientRequestApp
    {
        public int installments { get; set; }
    }
}
