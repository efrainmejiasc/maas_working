using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices
{
    public interface IMaasHttpRequestService
    {
        Task<T> Get<T>(string url) where T : new();
        Task<T> Post<T>(string url, string json_content = "") where T : new();
        Task<T> PostCommonPropertyAsync<T>(string url, string json_content) where T : CommonPropertyResponseDto, new();
    }
}
