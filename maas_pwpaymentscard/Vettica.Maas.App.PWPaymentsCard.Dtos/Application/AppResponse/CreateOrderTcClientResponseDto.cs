using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;



namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    public class CreateOrderTcClientResponseDto : CommonPropertyResponseDto
    {
        public CreateOrderTcClientResponseApp data { get; set; }
    }

    public class CreateOrderTcClientResponseApp
    {
        public string message { get; set; }
        public int code { get; set; }
        public DateTime? current_time { get; set; }
        public OrderCreateOrderTcClientResponseApp order { get; set; }
        public ClientCreateOrderTcClientResponseApp client { get; set; }
        public ExtraDataCreateOrderTcClientResponseApp extra_data { get; set; }
        public string validation_hash { get; set; }
    }

    public class ClientCreateOrderTcClientResponseApp
    {
        public string uuid { get; set; }
    }

    public class ExtraDataCreateOrderTcClientResponseApp
    {
        public PaymentCreateOrderTcClientResponseApp payment { get; set; }
    }

    public class OrderCreateOrderTcClientResponseApp
    {
        public string uuid { get; set; }
        public DateTime? created { get; set; }
        public DateTime? created_from_client_timezone { get; set; }
        public int amount { get; set; }
        public string currency { get; set; }
        public bool paid { get; set; }
        public string status { get; set; }
        public bool safe { get; set; }
        public int refunded { get; set; }
        public object additional { get; set; }
        public string service { get; set; }
        public string service_uuid { get; set; }
        public string customer { get; set; }
        public object cof_txnid { get; set; }
        public List<object> transactions { get; set; }
        public string token { get; set; }
        public object ip { get; set; }
        public string reference { get; set; }
        public string dynamic_descriptor { get; set; }
        public object threeds_data { get; set; }
    }

    public class PaymentCreateOrderTcClientResponseApp
    {
        public string installments { get; set; }
    }
}
