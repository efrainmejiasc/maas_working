namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request
{
    public class PWCancelDeferredOrderRequestDto
    {
        public string order_uuid { get; set; }
        public string reference { get; set; }
    }
}
