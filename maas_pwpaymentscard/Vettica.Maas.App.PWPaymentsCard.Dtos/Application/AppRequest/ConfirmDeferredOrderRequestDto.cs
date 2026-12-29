namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class ConfirmDeferredOrderRequestDto
    {
        public string cognitoUserId { get; set; }
        public string order_uuid { get; set; }
        public string reference { get; set; }
    }
}
