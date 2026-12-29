namespace Vettica.Maas.App.MTParking.Dtos.Response
{
    public class UpdateCustomerResponseDto : CommonPropertyResponseDto
    {
        public UpdateCustomerResponse data { get; set; }
    }

    public class UpdateCustomerResponse
    {
        public string customerId { get; set; }
    }
}
