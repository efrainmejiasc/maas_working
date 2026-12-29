namespace Vettica.Maas.App.MTParking.Dtos.Response
{
    public class DeleteAutomaticAccessResponseDto : CommonPropertyResponseDto
    {
        public DeleteAutomaticAccessResponse data { get; set; }
    }

    public class DeleteAutomaticAccessResponse
    {
        public string placeId { get; set; }
        public string customerId { get; set; }
        public bool active { get; set; }
    }
}
