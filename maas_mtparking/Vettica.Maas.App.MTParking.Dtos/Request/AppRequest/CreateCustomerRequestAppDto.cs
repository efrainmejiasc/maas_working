using System.Text.Json.Serialization;

namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    public class CreateCustomerRequestAppDto : CommonPropertyRequestAppDto
    {
        public string name { get; set; }
        public string surname { get; set; }
        public string identificationNumber { get; set; }
        public string identificationType { get; set; }
        public string phoneNumber { get; set; }
        public string email { get; set; }
        public string customerName { get; set; }

        [JsonIgnore]
        public string externalId { get; set; }
        public bool autoAssign { get; set; }
        public List<CredentialCustomer> credentials { get; set; }
    }
}
