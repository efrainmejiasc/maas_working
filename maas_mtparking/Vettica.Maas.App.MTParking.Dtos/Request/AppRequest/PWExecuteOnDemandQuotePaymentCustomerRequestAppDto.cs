namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    public class PWExecuteOnDemandQuotePaymentCustomerRequestAppDto
    {
        public string cognitoUserId { get; set; }
        public List<string> pendingSessions { get; set; }
    }
}
