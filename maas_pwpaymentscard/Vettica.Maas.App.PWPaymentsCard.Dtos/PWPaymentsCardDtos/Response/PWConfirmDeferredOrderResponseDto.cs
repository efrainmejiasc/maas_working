namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response
{
    public class PWConfirmDeferredOrderResponseDto : CommonPropertyResponseDto
    {
        public PWConfirmDeferredOrderResponse data { get; set; }
    }

    public class PWConfirmDeferredOrderResponse
    {
        public int status { get; set; }
        public string message { get; set; }
        public ItemConfirmDeferredOrderResponse item { get; set; }
        public object errors { get; set; }
    }

    public class ClientConfirmDeferredOrderResponse
    {
        public string uuid { get; set; }
    }

    public class CofConfirmDeferredOrderResponse
    {
        public bool is_available { get; set; }
    }

    public class ExtraDataConfirmDeferredOrderResponse
    {
        public PaymentConfirmDeferredOrderResponse payment { get; set; }
    }

    public class ItemConfirmDeferredOrderResponse
    {
        public string message { get; set; }
        public int code { get; set; }
        public DateTime current_time { get; set; }
        public OrderConfirmDeferredOrderResponse order { get; set; }
        public ClientConfirmDeferredOrderResponse client { get; set; }
        public ExtraDataConfirmDeferredOrderResponse extra_data { get; set; }
        public string validation_hash { get; set; }
    }

    public class OrderConfirmDeferredOrderResponse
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
        public List<TransactionConfirmDeferredOrderResponse> transactions { get; set; }
        public object token { get; set; }
        public string ip { get; set; }
        public string reference { get; set; }
        public string dynamic_descriptor { get; set; }
        public object threeds_data { get; set; }
    }

    public class PaymentConfirmDeferredOrderResponse
    {
        public int installments { get; set; }
    }

    public class SourceConfirmDeferredOrderResponse
    {
        public string @object { get; set; }
        public string uuid { get; set; }
        public string type { get; set; }
        public string token { get; set; }
        public string brand { get; set; }
        public string country { get; set; }
        public string holder { get; set; }
        public int bin { get; set; }
        public string last4 { get; set; }
        public bool is_saved { get; set; }
        public string expire_month { get; set; }
        public string expire_year { get; set; }
        public string additional { get; set; }
        public string bank { get; set; }
        public object prepaid { get; set; }
        public string validation_date { get; set; }
        public string creation_date { get; set; }
        public object brand_description { get; set; }
        public string origin { get; set; }
        public CofConfirmDeferredOrderResponse cof { get; set; }
    }

    public class TransactionConfirmDeferredOrderResponse
    {
        public string uuid { get; set; }
        public DateTime created { get; set; }
        public DateTime created_from_client_timezone { get; set; }
        public string operative { get; set; }
        public int amount { get; set; }
        public string authorization { get; set; }
        public object processor_id { get; set; }
        public string status { get; set; }
        public string error { get; set; }
        public SourceConfirmDeferredOrderResponse source { get; set; }
        public object antifraud { get; set; }
        public object device { get; set; }
        public object error_details { get; set; }
        public List<object> metadata { get; set; }
    }

}
