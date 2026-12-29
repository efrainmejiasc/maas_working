using System.Text.Json.Serialization;


namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class ExecuteOrderTcClientRequestDto
    {
        public string cognitoUserId { get; set; }
        public int pwCustomerCardId { get; set; }
        public string order_uuid { get; set; }

        [JsonIgnore]
        public string card_uuid { get; set; }
        public string customer_ip { get; set; }
        public int idtransaction { get; set; }
        public bool successResponse { get; set; }
    }
}
