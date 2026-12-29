namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    public class CreateAutomaticAccessRequestAppDto : CommonPropertyRequestAppDto
    {
        public string? customerId { get; set; }
        public string placeId { get; set; }
    }
}
