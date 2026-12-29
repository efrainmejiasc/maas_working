using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Infrastructure.IServices
{
    public interface IAllyHttpRequestServices
    {
        Task<ICAuthorizationTokenResponseDto> AuthenticateIncomelecAsync(string url, string username, string password);
        Task<TOutput> GetAsync<TOutput>(string url, string bearerToken = "") where TOutput : CommonPropertyResponseDto, new();
        Task<TOutput> PostAsync<TOutput>(string url, string content = "", string bearerToken = "") where TOutput : CommonPropertyResponseDto, new();
    }
}
