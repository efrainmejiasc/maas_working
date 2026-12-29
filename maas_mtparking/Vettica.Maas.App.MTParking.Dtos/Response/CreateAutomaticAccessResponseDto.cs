namespace Vettica.Maas.App.MTParking.Dtos.Response
{
    public class CreateAutomaticAccessResponseDto : CommonPropertyResponseDto
    {
        public CreateAutomaticAccessResponse data { get; set; }
    }

    public class CreateAutomaticAccessResponse
    {
        public string placeId { get; set; }
        public string credentialId { get; set; }
        public bool? active { get; set; }
        public string customerId { get; set; }
    }
}
