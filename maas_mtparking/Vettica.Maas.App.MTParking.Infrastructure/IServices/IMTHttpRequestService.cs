using Vettica.Maas.App.MTParking.Dtos.Response;

namespace Vettica.Maas.App.MTParking.Infrastructure.IServices
{
    public interface IMTHttpRequestService
    {
        Task<TOutput> PostHttpRequestApiParking<TInput, TOutput>(string url, TInput model) where TOutput : CommonPropertyResponseDto, new();
        Task<TOutput> DeleteHttpRequestApiParking<TInput, TOutput>(string url, TInput model) where TOutput : CommonPropertyResponseDto, new();
        Task<TOutput> PatchHttpRequestApiParking<TInput, TOutput>(string url, TInput model) where TOutput : CommonPropertyResponseDto, new();
        Task<TOutput> GetHttpRequestApiParking<TOutput>(string url) where TOutput : CommonPropertyResponseDto, new();
    }
}
