using System.Text.Json.Serialization;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    public class RetrievePersonByCognitoResponseDto : CommonPropertyResponseDto
    {
        public RetrievePersonResponseApp data { get; set; }
    }

    public class RetrievePersonResponseApp
    {

        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("idenfificationType")]
        public string IdenfificationType { get; set; }

        [JsonPropertyName("identificationNumber")]
        public string IdentificationNumber { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("phone")]
        public string Phone { get; set; }

        [JsonPropertyName("createDate")]
        public DateTime CreateDate { get; set; }

        [JsonPropertyName("enabled")]
        public bool Enabled { get; set; }

        [JsonPropertyName("pwResponsePersonId")]
        public string PwResponsePersonId { get; set; }
    }


}
