using System.Text.Json.Serialization;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class RestrictionAddCardRequestDto
    {
        public string cognitoUserId { get; set; }

        [JsonIgnore]
        public string card_holder { get; set; }
        public string card_pan { get; set; }
        public string card_expiry_year { get; set; }
        public string card_expiry_month { get; set; }
        public string card_cvv { get; set; }
        public string typePl { get; set; }
        [JsonIgnore]
        public string card_expiry { get; set; }
        [JsonIgnore]
        public string card_last_four_number { get; set; }
        [JsonIgnore]
        public string? firmWareMobile { get; set; }
    }
}
