using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;


namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    public class CreateTransactionResponseDto : CommonPropertyResponseDto
    {
        public bool status { get; set; }
        public DataCreateTransactionResponseApp data { get; set; }
    }


    public class DataCreateTransactionResponseApp
    {
        public string id { get; set; }
        public string maasAppId { get; set; }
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
        public IdstatusCreateTransactionResponseApp idstatus { get; set; }
        public object paymentmethod { get; set; }
        public object mediodepago { get; set; }
    }

    public class IdstatusCreateTransactionResponseApp
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
    }
}
