namespace Vettica.Maas.App.MTParking.Dtos.Request
{
    public class CreateCustomerRequestDto
    {
        public string name { get; set; }
        public string surname { get; set; }
        public string identificationNumber { get; set; }
        public string identificationType { get; set; }
        public string phoneNumber { get; set; }
        public string email { get; set; }
        public string externalId { get; set; }
        public bool autoAssign { get; set; }
        public string countryCode { get; set; }
        public List<CredentialCustomer> credentials { get; set; }
    }

    public class CredentialCustomer
    {
        public string localIdentifier { get; set; }
        public string type { get; set; }
    }
}
