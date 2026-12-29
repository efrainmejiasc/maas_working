using Microsoft.AspNetCore.Http;

namespace Vettica.Maas.App.PWPaymentsCard.Common.ObservabilityLogs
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
