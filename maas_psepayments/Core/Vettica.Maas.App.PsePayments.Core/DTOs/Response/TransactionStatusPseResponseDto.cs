using System.Text.Json.Serialization;

namespace Vettica.Maas.App.PsePayments.Core.DTOs.Response;

public class TransactionStatusPseResponseListDto : CommonPropertyResponseDto
{
    public List<TransactionStatusPseResponseDto> TransactionStatusPseResponseDtos { get; set; }
}
public class TransactionStatusPseResponseDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; }
    [JsonPropertyName("externalorder")]
    public string ExternalOrder { get; set; }
    [JsonPropertyName("ip")]
    public string Ip { get; set; }
    [JsonPropertyName("idstatus")]
    public IdStatus IdStatus { get; set; }

    [JsonPropertyName("jsonresponse")]
    public string JsonResponse { get; set; }
}

public class IdStatus
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("nombre")]
    public string Nombre { get; set; }
}