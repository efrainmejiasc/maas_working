using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using System.Text;
using System.Text.Json;

namespace Vettica.Maas.App.PWPaymentsCard.Common.ObservabilityLogs
{
    /// <summary>
    /// Registra peticiones HTTP salientes realizadas por HttpClient, incluyendo método, URL, headers, cuerpo (opcional), código de respuesta y tiempo de respuesta.
    /// </summary>
    public class HttpLoggingHandler : DelegatingHandler
    {
        private const int MaxBodyLog = 1024;

        private readonly ILogger<HttpLoggingHandler> _logger;
        private readonly IConfiguration _configuration;

        public HttpLoggingHandler(
            ILogger<HttpLoggingHandler> logger,
            IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var startTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var method = request.Method.Method.ToUpper();
            var path = request.RequestUri?.AbsolutePath ?? "";
            var query = System.Web.HttpUtility.ParseQueryString(request.RequestUri?.Query ?? "")
                .Cast<string>()
                .ToDictionary(k => k, k =>
                    (object?)System.Web.HttpUtility.ParseQueryString(request.RequestUri!.Query)[k]);

            var log200Bodies = _configuration.GetValue<bool>("ObservabilityLogs:Log200BodiesOutgoing");

            string? requestBody = null;
            if (log200Bodies && request.Content is not null)
            {
                requestBody = await request.Content.ReadAsStringAsync(cancellationToken);
            }

            HttpResponseMessage? response = null;
            Exception? networkError = null;

            try
            {
                response = await base.SendAsync(request, cancellationToken);
            }
            catch (Exception ex)
            {
                networkError = ex;
            }

            var duration = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - startTime;

            if (networkError is not null)
            {
                using (LogContext.PushProperty("level", "ERROR"))
                using (LogContext.PushProperty("time", DateTime.Now))
                using (LogContext.PushProperty("requestId", RequestIdMiddleware.Current))
                using (LogContext.PushProperty("direction", "outgoing"))
                using (LogContext.PushProperty("req", new
                {
                    method,
                    url = path,
                    query,
                    body = ParseBody(requestBody), // <-- CORREGIDO
                    headers = new { host = request.RequestUri?.Host }
                }, true))
                using (LogContext.PushProperty("res", new { statusCode = (int?)null }, true))
                using (LogContext.PushProperty("err", new { message = networkError.Message }, true))
                using (LogContext.PushProperty("responseTime", duration))
                {
                    _logger.LogError($"{method} {path} failed");
                }

                throw networkError;
            }

            var statusCode = (int)response!.StatusCode;
            var shouldLogBody = log200Bodies || statusCode >= 400;

            string? responseBody = null;
            if (shouldLogBody && response.Content is not null)
            {
                responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            }

            using (LogContext.PushProperty("level", statusCode >= 500 ? "ERROR" : statusCode >= 400 ? "WARN" : "INFO"))
            using (LogContext.PushProperty("time", DateTime.Now))
            using (LogContext.PushProperty("requestId", RequestIdMiddleware.Current))
            using (LogContext.PushProperty("direction", "outgoing"))
            using (LogContext.PushProperty("req", new
            {
                method,
                url = path,
                query,
                body = ParseBody(requestBody), // <-- CORREGIDO
                headers = new { host = request.RequestUri?.Host }
            }, true))
            using (LogContext.PushProperty("res", new
            {
                statusCode,
                body = ParseBody(responseBody), // <-- CORREGIDO
                headers = response.Headers.ToDictionary(
                    h => h.Key,
                    h => (object?)string.Join(", ", h.Value))
            }, true))
            using (LogContext.PushProperty("responseTime", duration))
            {
                var msg = $"{method} {path} completed";

                if (statusCode >= 500)
                    _logger.LogError(msg);
                else if (statusCode >= 400)
                    _logger.LogWarning(msg);
                else
                    _logger.LogInformation(msg);
            }

            return response;
        }

        // --- MÉTODOS DE APOYO PARA EVITAR JsonElement EN LOS LOGS ---

        private static object? ParseBody(string? body)
        {
            if (string.IsNullOrWhiteSpace(body)) return null;
            if (body.Length > MaxBodyLog) return body[..MaxBodyLog] + "...[TRUNCATED]";

            try
            {
                using var doc = JsonDocument.Parse(body);
                return ExtractValue(doc.RootElement.Clone());
            }
            catch
            {
                return body; // Si no es JSON válido, devolver como string
            }
        }

        private static object? ExtractValue(JsonElement element)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    return element.EnumerateObject()
                        .ToDictionary(p => p.Name, p => ExtractValue(p.Value));
                case JsonValueKind.Array:
                    return element.EnumerateArray()
                        .Select(ExtractValue)
                        .ToList();
                case JsonValueKind.String:
                    return element.GetString();
                case JsonValueKind.Number:
                    return element.TryGetInt64(out var lValue) ? lValue : element.GetDouble();
                case JsonValueKind.True:
                    return true;
                case JsonValueKind.False:
                    return false;
                case JsonValueKind.Null:
                    return null;
                default:
                    return element.GetRawText();
            }
        }
    }
}
