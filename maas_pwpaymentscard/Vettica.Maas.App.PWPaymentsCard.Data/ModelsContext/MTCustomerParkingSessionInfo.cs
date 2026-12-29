namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext
{
    public class MTCustomerParkingSessionInfo
    {
        public string LocalIdentifier { get; set; }
        public string SessionId { get; set; }
        public string PlaceId { get; set; }
        public bool EndedSession { get; set; }
        public DateTime? ActualStart { get; set; }
        public string PaymentStatus { get; set; }
        public decimal Amount { get; set; }
    }
}
