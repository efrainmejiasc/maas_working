using System.Text.Json.Serialization;


namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request
{
    public class PWTokenizeCustomerCardRequestDto
    {
        public int idtransaction { get; set; }
        [JsonIgnore]
        public int idterminal { get; set; }
        public string card_holder { get; set; }
        public string card_pan { get; set; }
        public string card_expiry_year { get; set; }
        public string card_expiry_month { get; set; }
        public string card_cvv { get; set; }
        public bool autorizacionDatos { get; set; }
    }
}
