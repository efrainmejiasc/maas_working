using System.Text.Json.Serialization;


namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request
{
    public class PWCreateOrderTcClientRequestDto
    {
        public string url_ok { get; set; }
        public string url_ko { get; set; }
        public string description { get; set; }
        public string reference { get; set; }
        public string dynamic_descriptor { get; set; }

        [JsonIgnore]
        public int form_id { get; set; }
        [JsonIgnore]
        public int terminal_id { get; set; }
        public ExtraDataCreateOrderTcClientRequest extra_data { get; set; }
    }

    public class ExtraDataCreateOrderTcClientRequest
    {
        public PaymentCreateOrderTcClientRequest payment { get; set; }
    }

    public class PaymentCreateOrderTcClientRequest
    {
        public int installments { get; set; }
    }
}
