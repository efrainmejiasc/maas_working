using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;



namespace Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices
{
    public interface IPWHttpRequestService
    {
        Task<TOutput> GetHttpRequestApiTc<TOutput>(string url, string userId = "") where TOutput : CommonPropertyResponseDto, new();
        Task<TOutput> PostHttpRequestApiTc<TInput, TOutput>(string url, TInput model, string userId = "") where TOutput : CommonPropertyResponseDto, new();
    }
}
