using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;


namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class TokenizeCustomerCardRequestDto
    {
        [Required]
        public string cognitoUserId { get; set; }
        [Required]
        public int idtransaction { get; set; }
        [JsonIgnore]
        public int idterminal { get; set; }
        [Required]
        public string card_holder { get; set; }
        [Required]
        public string card_pan { get; set; }
        [Required]
        public string card_expiry_year { get; set; }
        [Required]
        public string card_expiry_month { get; set; }
        [Required]
        public string card_cvv { get; set; }
        [Required]
        public bool autorizacionDatos { get; set; }

        [JsonIgnore]
        public string? firmWareMobile { get; set; }
        public int modulePaymentMethodCardId { get; set; }
    }
}
