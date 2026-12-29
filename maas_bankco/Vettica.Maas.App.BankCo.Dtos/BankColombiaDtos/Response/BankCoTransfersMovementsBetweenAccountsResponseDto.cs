namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoTransfersMovementsBetweenAccountsResponseDto
    {
        public int IdWalletPayment { get; set; }
        public string FirmwareMobile { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime CancelDate { get; set; }
        public bool VoidedTransaction { get; set; }
        public string RelationShipId { get; set; }
        public string AccountTypeDestination { get; set; }
        public string AccountNumberDestination { get; set; }
        public double Amount { get; set; }
        public string TrackingId { get; set; }
        public string DescriptionTransaction { get; set; }
    }
}
