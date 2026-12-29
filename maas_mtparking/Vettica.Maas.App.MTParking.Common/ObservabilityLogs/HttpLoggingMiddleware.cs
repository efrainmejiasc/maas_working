using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using System;
using System.Text;
using System.Text.Json;


namespace Vettica.Maas.App.MTParking.Common.ObservabilityLogs
{
    /// <summary>
    /// Registra peticiones HTTP entrantes, incluyendo método, URL, headers, cuerpo (opcional) y tiempo de respuesta.
    /// </summary>
    public class HttpLoggingMiddleware : IMiddleware
    {
        private const int MaxBodyLog = 1024;
        private static readonly HashSet<string> SensitiveHeaders = new(StringComparer.OrdinalIgnoreCase) { "Authorization", "x-api-key", "set-cookie", "Bearer", "api-key" };
        private static readonly HashSet<string> IgnoredMethods = new(StringComparer.OrdinalIgnoreCase) { "OPTIONS", "HEAD" };
        private static readonly HashSet<string> IgnoredPaths = new(StringComparer.OrdinalIgnoreCase) { "/health" };

        private readonly ILogger<HttpLoggingMiddleware> _logger;
        private readonly IConfiguration _configuration;

        public HttpLoggingMiddleware(ILogger<HttpLoggingMiddleware> logger,
                                     IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            Exception? networkError = null;
            int statusCode = 500;

            var req = context.Request;

            if (IgnoredMethods.Contains(req.Method) || IgnoredPaths.Contains(req.Path))
            {
                await next(context);
                return;
            }

            var log200Bodies = _configuration.GetValue<bool>("ObservabilityLogs:Log200BodiesIncoming");
            var startTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            req.EnableBuffering();

            try
            {
                await next(context);
                statusCode = context.Response.StatusCode;
            }
            catch (Exception ex)
            {
                networkError = ex;
                statusCode = 500;
            }

            var responseTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - startTime;
            var isError = statusCode >= 400;
            var shouldLogBody = log200Bodies || isError;

            var reqData = new Dictionary<string, object?>
            {
                ["method"] = req.Method,
                ["url"] = $"{req.Path}{req.QueryString}",
                ["headers"] = RedactHeaders(req.Headers),
                ["remoteAddress"] = context.Connection.RemoteIpAddress?.ToString(),
                ["remotePort"] = context.Connection.RemotePort
            };

            if (shouldLogBody)
            {
                reqData["query"] = req.Query.ToDictionary(
                    k => k.Key,
                    v => (object?)v.Value.ToString());

                reqData["params"] = context.GetRouteData().Values.ToDictionary(
                    k => k.Key,
                    v => (object?)v.Value?.ToString());

                req.Body.Position = 0;

                using var reader = new StreamReader(req.Body, leaveOpen: true);
                var rawBody = await reader.ReadToEndAsync();

                reqData["body"] = rawBody.Length <= MaxBodyLog
                    ? RedactBody(rawBody)
                    : rawBody[..MaxBodyLog] + "...[TRUNCATED]";

                req.Body.Position = 0;
            }

            var resData = new Dictionary<string, object?>
            {
                ["statusCode"] = statusCode,
                ["headers"] = RedactHeaders(context.Response.Headers)
            };

            using (LogContext.PushProperty("level", statusCode >= 500 ? "ERROR" : statusCode >= 400 ? "WARN" : "INFO"))
            using (LogContext.PushProperty("time", DateTime.Now))
            using (LogContext.PushProperty("requestId", RequestIdMiddleware.Current))
            using (LogContext.PushProperty("direction", "incoming"))
            using (LogContext.PushProperty("req", reqData, destructureObjects: true))
            using (LogContext.PushProperty("res", resData, destructureObjects: true))
            using (LogContext.PushProperty("responseTime", responseTime))
            {
                var msg = $"{req.Method} {req.Path} completed";

                if (statusCode >= 500)
                    _logger.LogError(msg);
                else if (statusCode >= 400)
                    _logger.LogWarning(msg);
                else
                    _logger.LogInformation(msg);
            }

            if (networkError is not null)
                throw networkError;
        }

        private static Dictionary<string, object> RedactHeaders(IHeaderDictionary headers) =>
            headers.ToDictionary(
                h => h.Key,
                h => SensitiveHeaders.Contains(h.Key) ? "[REDACTED]" : (object)h.Value.ToString());

        private static object RedactBody(string rawBody)
        {
            try
            {
                // 1. Deserializamos a un diccionario simple
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var dictionary = JsonSerializer.Deserialize<Dictionary<string, object>>(rawBody, options);

                if (dictionary != null)
                {
                    var keysToRedact = new[] { "password", "token", "user_id", "client_id" };

                    // 2. Usamos una lista de llaves actuales para evitar errores de modificación durante la iteración
                    var keys = dictionary.Keys.ToList();
                    foreach (var key in keys)
                    {
                        if (keysToRedact.Any(k => k.Equals(key, StringComparison.OrdinalIgnoreCase)))
                        {
                            dictionary[key] = "[REDACTED]";
                        }
                        else if (dictionary[key] is JsonElement element)
                        {
                            // 3. ¡IMPORTANTE! Convertimos JsonElement a valores primitivos de C#
                            // Esto evita que salga el "ValueKind" en el log
                            dictionary[key] = ExtractValue(element);
                        }
                    }
                    return dictionary;
                }
                return rawBody;
            }
            catch
            {
                return rawBody;
            }
        }

        // Método auxiliar necesario para limpiar los JsonElement
        private static object? ExtractValue(JsonElement element)
        {
            return element.ValueKind switch
            {
                JsonValueKind.String => element.GetString(),
                JsonValueKind.Number => element.TryGetInt64(out var l) ? l : element.GetDouble(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Null => null,
                _ => element.GetRawText() // Para objetos complejos o arrays, lo deja como texto
            };
        }

    }
}
