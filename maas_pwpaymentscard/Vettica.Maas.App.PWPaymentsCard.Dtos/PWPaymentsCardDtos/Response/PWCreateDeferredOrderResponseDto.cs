namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response
{
    public class PWCreateDeferredOrderResponseDto : CommonPropertyResponseDto
    {
        public CreateDeferredOrderResponse data { get; set; }
    }

    public class CreateDeferredOrderResponse
    {
        public int status { get; set; }
        public string message { get; set; }
        public ItemCreateDeferredOrderResponse item { get; set; }
        public object errors { get; set; }
    }

    public class ClientCreateDeferredOrderResponse
    {
        public string uuid { get; set; }
    }

    public class ExtraDataCreateDeferredOrderResponse
    {
        public PaymentCreateDeferredOrderResponse payment { get; set; }
    }

    public class ItemCreateDeferredOrderResponse
    {
        public string message { get; set; }
        public int code { get; set; }
        public DateTime current_time { get; set; }
        public OrderCreateDeferredOrderResponse order { get; set; }
        public ClientCreateDeferredOrderResponse client { get; set; }
        public ExtraDataCreateDeferredOrderResponse extra_data { get; set; }
        public string validation_hash { get; set; }
    }

    public class OrderCreateDeferredOrderResponse
    {
        public string uuid { get; set; }
        public DateTime created { get; set; }
        public DateTime created_from_client_timezone { get; set; }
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

    public class PaymentCreateDeferredOrderResponse
    {
        public int installments { get; set; }
    }
}
