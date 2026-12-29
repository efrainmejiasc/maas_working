namespace Vettica.Maas.App.MTParking.Dtos.Response.AppResponse
{
    public class PWExecuteOnDemandQuotePaymentResponseAppDto : CommonPropertyResponseDto
    {
        public string maasAppId { get; set; }
        public string order_uuid { get; set; }
    }
}
