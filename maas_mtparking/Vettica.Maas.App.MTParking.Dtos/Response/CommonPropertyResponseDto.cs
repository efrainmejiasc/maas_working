using System.Text.Json.Serialization;

namespace Vettica.Maas.App.MTParking.Dtos.Response
{
    public class CommonPropertyResponseDto
    {
        public int httpCode { get; set; }
        public bool statusRequest { get; set; }
        public string moreInformation { get; set; }

        [JsonIgnore]
        public string objJson { get; set; }
    }
}
