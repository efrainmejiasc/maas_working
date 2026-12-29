using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.Infrastructure.Logging.Identity
{
    public class RequestIdMiddleware : IMiddleware
    {
        private static readonly AsyncLocal<string?> _requestId = new();
        public static string? Current => _requestId.Value;

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            _requestId.Value = Guid.NewGuid().ToString();
            await next(context);
            _requestId.Value = null;
        }
    }
}