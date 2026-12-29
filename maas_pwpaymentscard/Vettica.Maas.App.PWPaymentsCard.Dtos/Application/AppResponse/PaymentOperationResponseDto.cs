using System.Text.Json.Serialization;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    public class PaymentOperationResponseDto : CommonPropertyResponseDto
    {
        [JsonPropertyName("data")]
        public PaymentOperationResponse Data { get; set; }
    }
    public class PaymentOperationResponse
    {
        [JsonPropertyName("maasAppId")]
        public string MaasAppId { get; set; }

        [JsonPropertyName("transactionId")]
        public string TransactionId { get; set; }

        [JsonPropertyName("order_uuid")]
        public string Order_Uuid { get; set; }
    }
}
