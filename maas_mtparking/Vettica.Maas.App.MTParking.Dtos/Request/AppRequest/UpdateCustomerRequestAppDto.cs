using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    public class UpdateCustomerRequestAppDto : CommonPropertyRequestAppDto
    {
        [Required]
        public string identificationNumber { get; set; }
        [Required]
        public string identificationType { get; set; }
        public bool autoAssign { get; set; }//*
        public bool automaticAccess { get; set; }//*
        [Required]
        public string customerName { get; set; }

        [JsonIgnore]
        public string customerId { get; set; }//*
        public List<CredentialUpdateCustomerAppRequest> credentials { get; set; }
    }

    public class CredentialUpdateCustomerAppRequest
    {
        public string type { get; set; }

        public string localIdentifier { get; set; }

        [Required]
        public string currentType { get; set; }
        [Required]
        public string currentLocalIdentifier { get; set; }
    }
}
