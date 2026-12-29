namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response
{
    public class PWExecuteOrderTcClientGlobalResponseDto : CommonPropertyResponseDto
    {
        public PWExecuteOrderTcClientGlobalResponse data { get; set; }
    }


    public class PWExecuteOrderTcClientGlobalResponse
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
        public DateTime? paymentedat { get; set; }
        public object firstjsonresponse { get; set; }
        public object clearsaferesponse { get; set; }
        public object originalAmount { get; set; }
        public object conversionRate { get; set; }
        public object discountedamount { get; set; }
        public bool isRedeban { get; set; }
        public int consultaActual { get; set; }
        public IdpersonExecuteOrderTcClientGlobalResponse idperson { get; set; }
        public IdstatusExecuteOrderTcClientGlobalResponse idstatus { get; set; }
        public PaymentmethodExecuteOrderTcClientGlobalResponse paymentmethod { get; set; }
        public IdformExecuteOrderTcClientGlobalResponse idform { get; set; }
        public object idlinkpagoabierto { get; set; }
        public object idlinkpago { get; set; }
        public CurrencycodeExecuteOrderTcClientGlobalResponse currencycode { get; set; }
        public List<object> transactionservices { get; set; }
    }

    public class CurrencycodeExecuteOrderTcClientGlobalResponse
    {
        public int id { get; set; }
        public string name { get; set; }
        public string code { get; set; }
        public string symbol { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
    }

    public class IdformExecuteOrderTcClientGlobalResponse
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
        public IdterminalExecuteOrderTcClientGlobalResponse idterminal { get; set; }
    }

    public class IdmerchantExecuteOrderTcClientGlobalResponse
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
        public string codigo_ciiu { get; set; }
        public object asobancariaBankCode { get; set; }
        public object asobancariaAccountNumber { get; set; }
        public DateTime? createdat { get; set; }
        public DateTime? updatedat { get; set; }
        public string persontype { get; set; }
        public bool autorizacionSendEmails { get; set; }
        public List<object> autorizacionEmails { get; set; }
        public bool testMechant { get; set; }
        public object preRegistroId { get; set; }
        public string origenCompliance { get; set; }
        public string urlRetorno { get; set; }
        public bool ismarcablanca { get; set; }
        public bool enablet2p { get; set; }
        public int membersmaximum { get; set; }
        public object email_validation { get; set; }
    }

    public class IdpersonExecuteOrderTcClientGlobalResponse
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
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
        public object deletedat { get; set; }
    }

    public class IdstatusExecuteOrderTcClientGlobalResponse
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
    }

    public class IdterminalExecuteOrderTcClientGlobalResponse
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
        public IdmerchantExecuteOrderTcClientGlobalResponse idmerchant { get; set; }
    }

    public class PaymentmethodExecuteOrderTcClientGlobalResponse
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public DateTime? createdat { get; set; }
        public DateTime? updatedat { get; set; }
        public string estado { get; set; }
        public object mensaje { get; set; }
    }

}
