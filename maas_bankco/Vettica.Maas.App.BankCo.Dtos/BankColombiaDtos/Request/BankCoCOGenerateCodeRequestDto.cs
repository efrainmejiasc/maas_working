using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public class BankCoCOGenerateCodeRequestDto
    {
        [Required]
        [JsonProperty("data")]
        public BankCoCOGenerateCodeRequestData Data { get; set; }
        public string ip { get; set; }
        public string firmwareMobile { get; set; }
        public string documentNumber { get; set; }

    }

    public partial class BankCoCOGenerateCodeRequestData
    {
        [Required]
        [JsonProperty("customer")]
        public Customer Customer { get; set; }

        [JsonProperty("codeConfirmation")]
        public CodeConfirmation CodeConfirmation { get; set; }
    }

    public partial class CodeConfirmation
    {
        [Required]
        [JsonProperty("confirmId")]
        public string ConfirmId { get; set; }
    }

    public partial class Customer
    {
        [Required]
        [JsonProperty("identification")]
        public Identification Identification { get; set; }
    }

    public partial class Identification
    {
        [Required]
        [JsonProperty("relationshipId")]
        public string RelationshipId { get; set; }
    }
}
