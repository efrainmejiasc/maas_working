namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    public class DeleteAutomaticAccessRequestAppDto : CommonPropertyRequestAppDto
    {
        public string? customerId { get; set; }
        public string placeId { get; set; }
    }
}
