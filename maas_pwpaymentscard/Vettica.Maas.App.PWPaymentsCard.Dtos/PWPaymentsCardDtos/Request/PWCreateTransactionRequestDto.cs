using System.Text.Json.Serialization;


namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request
{
    public class PWCreateTransactionRequestDto
    {
        [JsonIgnore]
        public int form_id { get; set; }
        [JsonIgnore]
        public int terminal_id { get; set; }

        public string idperson { get; set; }
        public string amount { get; set; }
        public string external_order { get; set; }
        public string ip { get; set; }
        public string additionalData { get; set; }
        public string currencycode { get; set; }
    }
}
