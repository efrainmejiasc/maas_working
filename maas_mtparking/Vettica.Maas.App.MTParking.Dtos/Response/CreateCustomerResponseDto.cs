namespace Vettica.Maas.App.MTParking.Dtos.Response
{
    public class CreateCustomerResponseDto : CommonPropertyResponseDto
    {
        public CreateCustomerResponse data { get; set; }
    }

    public class CreateCustomerResponse
    {
        public string customerId { get; set; }
        public string channelId { get; set; }
        public string name { get; set; }
        public string surName { get; set; }
        public string externalId { get; set; }
        public string customerName { get; set; }
    }
}
