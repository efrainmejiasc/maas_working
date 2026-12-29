using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.DTOs.Response
{
    public class BankListResponseDto : CommonPropertyResponseDto
    {
        [JsonPropertyName("bancos")]
        public List<BancoDto> Bancos { get; set; } = new();
    }

    public class BancoDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [JsonPropertyName("codigoach")]
        public string CodigoAch { get; set; } = string.Empty;

        [JsonPropertyName("estado")]
        public bool Estado { get; set; }

        [JsonPropertyName("createdat")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("updatedat")]
        public DateTime? UpdatedAt { get; set; }
    }
}
