using Vettica.Maas.App.MTParking.Dtos.Response;

namespace Vettica.Maas.App.MTParking.Infrastructure.IServices
{
    public interface IMaasHttpRequestService
    {
        Task<T> Get<T>(string url) where T : new();
        Task<T> Post<T>(string url, string json_content = "") where T : new();
        Task<TOutput> PostCommonAsync<TInput, TOutput>(string url, string json_content) where TOutput : CommonPropertyResponseDto, new();
    }
}
