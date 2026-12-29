using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PsePayments.Core.DTOs.Response;

namespace Vettica.Maas.App.PsePayments.Core.Interfaces.PWService
{
    public interface IPWHttpService
    {
        Task<TOutput> PostHttpRequestApi<TInput, TOutput>(string url, string model) where TOutput : CommonPropertyResponseDto, new();
        Task<TOutput> GetHttpRequestApi<TOutput>(string url) where TOutput : CommonPropertyResponseDto, new();
    }
}
