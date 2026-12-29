using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.DTOs.Response
{
    public class CreatePurchasePseResponseDto : CommonPropertyResponseDto
    {
        [JsonPropertyName("purchase_id")]
        public string? Purchase_id { get; set; }

        [JsonPropertyName("payment_id")]
        public string? Payment_id { get; set; }

        [JsonPropertyName("createDate")]
        public string CreateDate { get; set; }
    }
}
