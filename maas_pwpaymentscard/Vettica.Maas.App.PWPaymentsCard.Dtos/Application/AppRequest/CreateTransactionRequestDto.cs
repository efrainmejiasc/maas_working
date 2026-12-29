using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;


namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class CreateTransactionRequestDto
    {
        [Required]
        public string cognitoUserId { get; set; }
        [Required]
        public string idperson { get; set; }
        [Required]
        public string amount { get; set; }
        [Required]
        public string external_order { get; set; }
        [Required]
        public string ip { get; set; }
        [Required]
        public string currencycode { get; set; }

        public string additionalData { get; set; }
        public string moduleName { get; set; }


        [JsonIgnore]
        public int form_id { get; set; }
        [JsonIgnore]
        public int terminal_id { get; set; }

        [JsonIgnore]
        public string internal_procces { get; set; }
    }
}
