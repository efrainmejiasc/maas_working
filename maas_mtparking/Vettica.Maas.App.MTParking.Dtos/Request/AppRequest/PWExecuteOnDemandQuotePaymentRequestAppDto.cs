namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    public class PWExecuteOnDemandQuotePaymentRequestAppDto
    {
        public string cognitoUserId { get; set; }
        public string amount { get; set; }
        public string external_order { get; set; }
        public string maasAppIdDeferred { get; set; }
    }
}
