namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response
{
    public class PWExecuteOrderDeferredGlobalResponseDto : CommonPropertyResponseDto
    {
        public PWExecuteOrderDeferredGlobalResponse data { get; set; }
    }

    public class PWExecuteOrderDeferredGlobalResponse
    {
        public int status { get; set; }
        public string message { get; set; }
        public ItemExecuteOrderDeferredGlobalResponse item { get; set; }
        public object errors { get; set; }
    }

    public class CurrencycodeExecuteOrderDeferredGlobalResponse
    {
        public int id { get; set; }
        public string name { get; set; }
        public string code { get; set; }
        public string symbol { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
    }

    public class IdformExecuteOrderDeferredGlobalResponse
    {
        public string id { get; set; }
        public string name { get; set; }
        public bool testmode { get; set; }
        public bool esabierto { get; set; }
        public bool status { get; set; }
        public bool customizable { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
        public object deletedat { get; set; }
        public IdterminalExecuteOrderDeferredGlobalResponse idterminal { get; set; }
    }

    public class IdmerchantExecuteOrderDeferredGlobalResponse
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
        public object asobancariaBankCode { get; set; }
        public object asobancariaAccountNumber { get; set; }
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
        public bool enablet2p { get; set; }
        public int membersmaximum { get; set; }
        public string email_validation { get; set; }
        public bool enableDataphone { get; set; }
        public object adviser { get; set; }
        public object registerFinishDate { get; set; }
    }

    public class IdparametroExecuteOrderDeferredGlobalResponse
    {
        public int id { get; set; }
        public string nombreparametro { get; set; }
        public bool estado { get; set; }
        public DateTime? createat { get; set; }
        public object updateat { get; set; }
        public object deleteat { get; set; }
    }

    public class IdpersonExecuteOrderDeferredGlobalResponse
    {
        public string id { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string treatment { get; set; }
        public string gender { get; set; }
        public string identification { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public string address { get; set; }
        public string zipcode { get; set; }
        public object borndate { get; set; }
        public DateTime? issuedate { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
        public object deletedat { get; set; }
    }

    public class IdserviceExecuteOrderDeferredGlobalResponse
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public DateTime? createdat { get; set; }
        public DateTime? updatedat { get; set; }
        public string estado { get; set; }
        public bool istransactional { get; set; }
        public object mensaje { get; set; }
    }

    public class IdstatusExecuteOrderDeferredGlobalResponse
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
    }

    public class IdTarjetaExecuteOrderDeferredGlobalResponse
    {
        public string id { get; set; }
        public string uuidPl { get; set; }
        public string customerId { get; set; }
        public string typeObject { get; set; }
        public string typePl { get; set; }
        public string token { get; set; }
        public string brand { get; set; }
        public string country { get; set; }
        public string holder { get; set; }
        public string last4 { get; set; }
        public bool isSaved { get; set; }
        public string additional { get; set; }
        public string bank { get; set; }
        public object prepaid { get; set; }
        public string bin { get; set; }
        public object validationDate { get; set; }
        public DateTime? creationDate { get; set; }
        public object brandDescription { get; set; }
        public bool autorizacion1581 { get; set; }
        public bool status { get; set; }
    }

    public class IdterminalExecuteOrderDeferredGlobalResponse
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
        public bool diferred_payments { get; set; }
        public bool single_subscriptions { get; set; }
        public bool enablecardtokenization { get; set; }
        public bool reprocess_reference_payments { get; set; }
        public IdmerchantExecuteOrderDeferredGlobalResponse idmerchant { get; set; }
    }

    public class IdtypeExecuteOrderDeferredGlobalResponse
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
    }

    public class ItemExecuteOrderDeferredGlobalResponse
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
        public string jsonresponse { get; set; }
        public string additionaldata { get; set; }
        public object responseUrl { get; set; }
        public bool validateResponse { get; set; }
        public object paymentedat { get; set; }
        public object firstjsonresponse { get; set; }
        public object clearsaferesponse { get; set; }
        public object originalAmount { get; set; }
        public object conversionRate { get; set; }
        public object discountedamount { get; set; }
        public bool isRedeban { get; set; }
        public int consultaActual { get; set; }
        public IdpersonExecuteOrderDeferredGlobalResponse idperson { get; set; }
        public IdstatusExecuteOrderDeferredGlobalResponse idstatus { get; set; }
        public PaymentmethodExecuteOrderDeferredGlobalResponse paymentmethod { get; set; }
        public IdformExecuteOrderDeferredGlobalResponse idform { get; set; }
        public object idlinkpagoabierto { get; set; }
        public object idlinkpago { get; set; }
        public CurrencycodeExecuteOrderDeferredGlobalResponse currencycode { get; set; }
        public IdTarjetaExecuteOrderDeferredGlobalResponse idTarjeta { get; set; }
        public List<TransactionserviceExecuteOrderDeferredGlobalResponse> transactionservices { get; set; }
    }

    public class PaymentmethodExecuteOrderDeferredGlobalResponse
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public DateTime? createdat { get; set; }
        public DateTime? updatedat { get; set; }
        public string estado { get; set; }
        public bool istransactional { get; set; }
        public object mensaje { get; set; }
        public List<ServicetypeExecuteOrderDeferredGlobalResponse> servicetypes { get; set; }
        public List<SeriviceparametroExecuteOrderDeferredGlobalResponse> seriviceparametros { get; set; }
    }

    public class SeriviceparametroExecuteOrderDeferredGlobalResponse
    {
        public int id { get; set; }
        public bool estado { get; set; }
        public DateTime? createat { get; set; }
        public object updateat { get; set; }
        public object deleteat { get; set; }
        public IdparametroExecuteOrderDeferredGlobalResponse idparametro { get; set; }
    }

    public class ServicetypeExecuteOrderDeferredGlobalResponse
    {
        public int id { get; set; }
        public IdtypeExecuteOrderDeferredGlobalResponse idtype { get; set; }
    }

    public class TransactionserviceExecuteOrderDeferredGlobalResponse
    {
        public int id { get; set; }
        public string jsonresp { get; set; }
        public bool status { get; set; }
        public DateTime? createAt { get; set; }
        public object updateAt { get; set; }
        public string endpoint { get; set; }
        public string request { get; set; }
        public IdserviceExecuteOrderDeferredGlobalResponse idservice { get; set; }
    }

}
