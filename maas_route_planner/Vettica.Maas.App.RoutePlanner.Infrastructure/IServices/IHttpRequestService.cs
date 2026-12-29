using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;


namespace Vettica.Maas.App.RoutePlanner.Infrastructure.IServices
{
    public interface IHttpRequestService
    {
        Task<TOutput> Get<TOutput>(string url) where TOutput : CommonPropertyResponseDto, new();
        Task<TOutput> Post<TOutput>(string url, string json_content = "") where TOutput : CommonPropertyResponseDto, new();
        Task<TOutput> GetInformation<TOutput>(string url, string accessId) where TOutput : CommonPropertyResponseDto, new();
    }
}
