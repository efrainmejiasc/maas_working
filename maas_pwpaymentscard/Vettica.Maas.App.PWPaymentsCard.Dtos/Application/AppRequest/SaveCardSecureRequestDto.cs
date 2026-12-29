using System.Text.Json.Serialization;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class SaveCardSecureRequestDto
    {
        public string cognitoUserId { get; set; }
        public string moduleName { get; set; }

        [JsonIgnore]
        public string additional { get; set; }
        public string card_cvv { get; set; }
        public string card_expiry_month { get; set; }
        public string card_expiry_year { get; set; }
        public string card_holder { get; set; }
        public string card_pan { get; set; }
        public string customer_ext_id { get; set; }
        public string idsubscripcion { get; set; }
        public string idtransaction { get; set; }
        public bool validate { get; set; }
    }
}
