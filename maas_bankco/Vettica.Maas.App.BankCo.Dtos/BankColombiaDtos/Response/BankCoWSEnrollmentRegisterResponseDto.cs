using Newtonsoft.Json;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoWSEnrollmentRegisterResponseDto : CommonPropertyResponseDto
    {
        public DataWSEnrollmentRegisterResponse data { get; set; }
    }

    public class CustomerWSEnrollmentRegisterResponse
    {
        public RelationshipWSEnrollmentRegisterResponse relationship { get; set; }
    }

    public class DataWSEnrollmentRegisterResponse
    {
        [JsonProperty("customer")]
        public CustomerWSEnrollmentRegisterResponse customer { get; set; }

        [JsonProperty("aditionalMessage")]
        public string aditionalMessage { get; set; }

        [JsonProperty("customerResponse")]
        public CustomerWSEnrollmentRegisterResponse customerResponse { get; set; }

        [JsonProperty("confirmId")]
        public string confirmId { get; set; }

        public bool enabledTransaction { get; set; }
    }

    public class RelationshipWSEnrollmentRegisterResponse
    {
        public string relationshipId { get; set; }
    }
}
