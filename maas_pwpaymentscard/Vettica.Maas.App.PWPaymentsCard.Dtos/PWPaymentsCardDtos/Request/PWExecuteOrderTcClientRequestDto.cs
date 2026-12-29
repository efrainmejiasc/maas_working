namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request
{
    public class PWExecuteOrderTcClientRequestDto
    {
        public string order_uuid { get; set; }
        public string card_uuid { get; set; }
        public string customer_ip { get; set; }
        public int idtransaction { get; set; }
        public bool successResponse { get; set; }
    }
}
