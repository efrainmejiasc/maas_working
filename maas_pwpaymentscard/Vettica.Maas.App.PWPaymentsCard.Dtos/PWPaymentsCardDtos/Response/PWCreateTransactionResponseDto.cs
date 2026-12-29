using System.Text.Json.Serialization;


namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response
{
    public class PWCreateTransactionResponseDto : CommonPropertyResponseDto
    {
        public bool status { get; set; }
        public DataCreateTransactionResponse data { get; set; }
        public DataInternalCreateTransactionResponse dataInternal { get; set; }
    }


    public class CurrencycodeCreateTransactionResponse
    {
        public int id { get; set; }
        public string name { get; set; }
        public string code { get; set; }
        public string symbol { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
    }

    public class DataCreateTransactionResponse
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
        public object updatedat { get; set; }
        public object deletedat { get; set; }
        [JsonIgnore]
        public string jsonresponse { get; set; }
        public string additionaldata { get; set; }
        public object responseUrl { get; set; }
        public bool validateResponse { get; set; }
        public object firstjsonresponse { get; set; }
        public object clearsaferesponse { get; set; }
        public object paymentedat { get; set; }
        public object originalAmount { get; set; }
        public object conversionRate { get; set; }
        public int consultaActual { get; set; }
        public bool isRedeban { get; set; }
        public IdpersonCreateTransactionResponse idperson { get; set; }
        public IdstatusCreateTransactionResponse idstatus { get; set; }
        public object paymentmethod { get; set; }
        public object mediodepago { get; set; }
        public IdformCreateTransactionResponse idform { get; set; }
        public CurrencycodeCreateTransactionResponse currencycode { get; set; }
    }

    public class IdformCreateTransactionResponse
    {
        public string id { get; set; }
        public string name { get; set; }
        public bool testmode { get; set; }
        public bool esabierto { get; set; }
        public bool status { get; set; }
        public bool customizable { get; set; }
        public IdterminalCreateTransactionResponse idterminal { get; set; }
    }

    public class IdidentificationtypeCreateTransactionResponse
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public string code { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
        public string iddavivienda { get; set; }
        public bool status { get; set; }
    }

    public class IdmerchantCreateTransactionResponse
    {
        public string id { get; set; }
        public string name { get; set; }
        public string logo { get; set; }
        public string url { get; set; }
        public string contactinfo { get; set; }
        public string contactname { get; set; }
        public string phone { get; set; }
        public string city { get; set; }
        public string addressone { get; set; }
        public string addresstwo { get; set; }
        public string zipcode { get; set; }
        public string legaldocument { get; set; }
        public string apikey { get; set; }
        public object codigo_ciiu { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
        public string persontype { get; set; }
        public bool autorizacionSendEmails { get; set; }
        public List<object> autorizacionEmails { get; set; }
        public bool testMechant { get; set; }
        public object preRegistroId { get; set; }
        public string origenCompliance { get; set; }
        public object urlRetorno { get; set; }
        public bool ismarcablanca { get; set; }
        public int membersmaximum { get; set; }
        public string email_validation { get; set; }
        public int limiteFallidasPorHora { get; set; }
    }

    public class IdpersonCreateTransactionResponse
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
        public IdidentificationtypeCreateTransactionResponse ididentificationtype { get; set; }
    }

    public class IdstatusCreateTransactionResponse
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
    }

    public class IdterminalCreateTransactionResponse
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public string webhook { get; set; }
        public DateTime? createdat { get; set; }
        public DateTime? updatedat { get; set; }
        public bool useclarsafe { get; set; }
        public bool habilitasubscripciones { get; set; }
        public bool reprocesarestados { get; set; }
        public bool habilitarnotificaciones { get; set; }
        public bool isdefaultmarcablanca { get; set; }
        public bool use3ds { get; set; }
        public bool red { get; set; }
        public bool enablecardtokenization { get; set; }
        public IdmerchantCreateTransactionResponse idmerchant { get; set; }
    }

    public class ClientCreateTransactionResponse
    {
        public string uuid { get; set; }
    }

    public class ExtraDataCreateTransactionResponse
    {
        public PaymentCreateTransactionResponse payment { get; set; }
    }

    public class OrderCreateTransactionResponse
    {
        public string uuid { get; set; }
        public DateTime? created { get; set; }
        public DateTime? created_from_client_timezone { get; set; }
        public decimal amount { get; set; }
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

    public class PaymentCreateTransactionResponse
    {
        public string installments { get; set; }
    }

    public class DataInternalCreateTransactionResponse
    {
        public string message { get; set; }
        public int code { get; set; }
        public DateTime? current_time { get; set; }
        public OrderCreateTransactionResponse order { get; set; }
        public ClientCreateTransactionResponse client { get; set; }
        public ExtraDataCreateTransactionResponse extra_data { get; set; }
        public string validation_hash { get; set; }
    }

}
