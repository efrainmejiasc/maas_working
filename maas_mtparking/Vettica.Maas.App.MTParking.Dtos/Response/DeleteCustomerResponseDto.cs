namespace Vettica.Maas.App.MTParking.Dtos.Response
{
    public class DeleteCustomerResponseDto : CommonPropertyResponseDto
    {
        public DeleteCustomerResponse data { get; set; }
    }

    public class DeleteCustomerResponse
    {
        public string customerId { get; set; }
        public string channelId { get; set; }
        public string name { get; set; }
        public string externalId { get; set; }
    }
}
