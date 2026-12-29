using System.Text.Json.Serialization;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class CreateDeferredOrderRequestDto
    {
        public string cognitoUserId { get; set; }
        [JsonIgnore]

        public string amount { get; set; }
        public string url_ok { get; set; }
        public string url_ko { get; set; }
        public string description { get; set; }
        public string reference { get; set; }
        public string dynamic_descriptor { get; set; }

        public string customer_ext_id { get; set; }
        public string secure { get; set; } // no requerido
        public string url_post { get; set; } // no requerido
        public int pwCustomerCardId { get; set; }
        public string moduleName { get; set; }

        public ExtraDataCreateOrderTcClientRequest extra_data { get; set; }

    }
}
