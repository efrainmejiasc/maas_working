using System.Text.Json.Serialization;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;


namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    public class RetrieveTransactionResponseDto : CommonPropertyResponseDto
    {
        public RetrieveTransactionResponseApp data { get; set; }
        public DataInternalRetrieveTransactionResponseApp dataInternal { get; set; }
    }

    public class RetrieveTransactionResponseApp
    {
        public string id { get; set; }
        public bool issubscription { get; set; }
        public int amount { get; set; }
        public string externalorder { get; set; }
        public object urllanding { get; set; }
        public string origen { get; set; }
        public object nextpaymentdate { get; set; }
        public string ip { get; set; }
        public string fullname { get; set; }
        public object status { get; set; }
        public DateTime? createdat { get; set; }
        public DateTime? updatedat { get; set; }
        public object deletedat { get; set; }

        [JsonIgnore]
        public string jsonresponse { get; set; }
        public string additionaldata { get; set; }
        public object responseUrl { get; set; }
        public bool validateResponse { get; set; }
        public object firstjsonresponse { get; set; }
        public object clearsaferesponse { get; set; }
        public DateTime? paymentedat { get; set; }
        public object originalAmount { get; set; }
        public object conversionRate { get; set; }
        public int consultaActual { get; set; }
        public bool isRedeban { get; set; }
        public IdpersonRetrieveTransactionResponseApp idperson { get; set; }
        public IdstatusRetrieveTransactionResponseApp idstatus { get; set; }
        public IdformRetrieveTransactionResponseApp idform { get; set; }
        public PaymentmethodRetrieveTransactionResponseApp paymentmethod { get; set; }
        public object idlinkpagoabierto { get; set; }
        public object idlinkpago { get; set; }
    }
    public class IdformRetrieveTransactionResponseApp
    {
        public string id { get; set; }
        public string name { get; set; }
        public bool testmode { get; set; }
        public bool esabierto { get; set; }
        public bool status { get; set; }
        public bool customizable { get; set; }
    }

    public class IdpersonRetrieveTransactionResponseApp
    {
        public string id { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public object treatment { get; set; }
        public object gender { get; set; }
        public string identification { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public string address { get; set; }
        public string zipcode { get; set; }
        public object borndate { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
        public object deletedat { get; set; }
    }

    public class IdstatusRetrieveTransactionResponseApp
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
    }

    public class PaymentmethodRetrieveTransactionResponseApp
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public DateTime? createdat { get; set; }
        public DateTime? updatedat { get; set; }
        public string estado { get; set; }
        public object mensaje { get; set; }
    }

    //******************************************************************
    public class AntifraudRetrieveTransactionResponseApp
    {
        public string evaluation { get; set; }
        public int score { get; set; }
        public int risk_score { get; set; }
        public int fraud_score { get; set; }
        public List<object> triggered_rules { get; set; }
    }

    public class ClientRetrieveTransactionResponseApp
    {
        public string uuid { get; set; }
    }

    public class CofRetrieveTransactionResponseApp
    {
        public bool is_available { get; set; }
    }

    public class ExtraDataRetrieveTransactionResponseApp
    {
        public PaymentRetrieveTransactionResponseApp payment { get; set; }
    }

    public class OrderRetrieveTransactionResponseApp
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
        public List<TransactionRetrieveTransactionResponseApp> transactions { get; set; }
        public object token { get; set; }
        public string ip { get; set; }
        public string reference { get; set; }
        public string dynamic_descriptor { get; set; }
        public object threeds_data { get; set; }
    }

    public class PaymentRetrieveTransactionResponseApp
    {
        public string installments { get; set; }
    }


    public class SourceRetrieveTransactionResponseApp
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
        public DateTime? validation_date { get; set; }
        public DateTime? creation_date { get; set; }
        public string brand_description { get; set; }
        public string origin { get; set; }
        public CofRetrieveTransactionResponseApp cof { get; set; }
    }

    public class TransactionRetrieveTransactionResponseApp
    {
        public string uuid { get; set; }
        public DateTime? created { get; set; }
        public DateTime? created_from_client_timezone { get; set; }
        public string operative { get; set; }
        public int amount { get; set; }
        public string authorization { get; set; }
        public string processor_id { get; set; }
        public string status { get; set; }
        public string error { get; set; }
        public SourceRetrieveTransactionResponseApp source { get; set; }
        public AntifraudRetrieveTransactionResponseApp antifraud { get; set; }
        public object device { get; set; }
        public object error_details { get; set; }
    }

    public class DataInternalRetrieveTransactionResponseApp
    {
        public string message { get; set; }
        public int code { get; set; }
        public DateTime? current_time { get; set; }
        public OrderRetrieveTransactionResponseApp order { get; set; }
        public ClientRetrieveTransactionResponseApp client { get; set; }
        public ExtraDataRetrieveTransactionResponseApp extra_data { get; set; }
        public string validation_hash { get; set; }
    }

}
