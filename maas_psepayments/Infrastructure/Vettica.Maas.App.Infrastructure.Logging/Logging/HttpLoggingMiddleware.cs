using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Vettica.Maas.App.Infrastructure.Logging.Identity;

namespace Vettica.Maas.App.Infrastructure.Logging.Logging
{
    public class HttpLoggingMiddleware : IMiddleware
    {
        private const int MaxBodyLog = 1024;

        private static readonly HashSet<string> SensitiveHeaders =
            new(StringComparer.OrdinalIgnoreCase) { "authorization", "x-api-key", "set-cookie" };
        private static readonly HashSet<string> IgnoredMethods =
            new(StringComparer.OrdinalIgnoreCase) { "OPTIONS", "HEAD" };
        private static readonly HashSet<string> IgnoredPaths =
            new(StringComparer.OrdinalIgnoreCase) { "/health" };

        private readonly ILogger<HttpLoggingMiddleware> _logger;
        public HttpLoggingMiddleware(ILogger<HttpLoggingMiddleware> logger) => _logger = logger;

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            Exception? networkError = null;
            int statusCode;

            var req = context.Request;
            if (IgnoredMethods.Contains(req.Method) || IgnoredPaths.Contains(req.Path))
            {
                await next(context);
                return;
            }

            var startTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            req.EnableBuffering();

            Stream originalBody = context.Response.Body;
            using var memStream = new MemoryStream();
            context.Response.Body = memStream;

            try
            {
                await next(context);

                statusCode = context.Response.StatusCode;
            }
            catch (Exception exception)
            {
                networkError = exception;
                statusCode = 500;
            }

            var responseTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - startTime;
            var isError = statusCode >= 400;

            var reqData = new Dictionary<string, object?>
            {
                ["method"] = req.Method,
                ["url"] = $"{req.Path}{req.QueryString}",
                ["headers"] = RedactHeaders(req.Headers),
                ["remoteAddress"] = context.Connection.RemoteIpAddress?.ToString(),
                ["remotePort"] = context.Connection.RemotePort,
            };

            if (isError)
            {
                reqData["query"] = req.Query.ToDictionary(k => k.Key, v => (object?)v.Value.ToString());
                reqData["params"] = context.GetRouteData().Values
                    .ToDictionary(k => k.Key, v => (object?)v.Value?.ToString());
                req.Body.Position = 0;

            }

            using var reader = new StreamReader(req.Body, leaveOpen: true);
            string rawBody = await reader.ReadToEndAsync();

            if (!String.IsNullOrEmpty(rawBody))
                reqData["body"] = rawBody.Length <= MaxBodyLog
                    ? RedactBody(rawBody)
                    : (object)(rawBody[..MaxBodyLog] + "...[TRUNCATED]");

            var resData = new Dictionary<string, object?>
            {
                ["statusCode"] = statusCode,
                ["headers"] = RedactHeaders(context.Response.Headers),
            };

            memStream.Position = 0;

            string responseBody = await new StreamReader(memStream).ReadToEndAsync();

            var res = context.Response;

            memStream.Position = 0;
            await memStream.CopyToAsync(originalBody);
            context.Response.Body = originalBody;

            if (!String.IsNullOrEmpty(responseBody))
                resData["body"] = responseBody.Length <= MaxBodyLog ? responseBody
                                                        : (object)(responseBody[..MaxBodyLog] + "...[TRUNCATED]");

            using (LogContext.PushProperty("level", (statusCode >= 500 ? "ERROR" : statusCode >= 400 ? "WARN" : "INFO")))
            using (LogContext.PushProperty("time", DateTime.Now))
            using (LogContext.PushProperty("requestId", RequestIdMiddleware.Current))
            using (LogContext.PushProperty("direction", "incoming"))
            using (LogContext.PushProperty("req", reqData, destructureObjects: true))
            using (LogContext.PushProperty("res", resData, destructureObjects: true))

            using (LogContext.PushProperty("responseTime", responseTime))
            {
                string msg = $"{req.Method} {req.Path} completed";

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

        private static Dictionary<string, string> RedactHeaders(IHeaderDictionary headers) =>
            headers.ToDictionary(
                h => h.Key,
                h => SensitiveHeaders.Contains(h.Key) ? "[REDACTED]" : h.Value.ToString());

        private static object RedactBody(string rawBody)
        {
            try
            {
                Dictionary<string, JsonElement> dict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(rawBody) ?? new Dictionary<string, JsonElement>();

                Dictionary<string, object> bodyDictionary = new Dictionary<string, object>();

                foreach (var key in new[] { "password", "token" })
                    if (dict.ContainsKey(key))
                        dict[key] = JsonSerializer.SerializeToElement("[REDACTED]");

                foreach (KeyValuePair<string, JsonElement> value in dict)
                {
                    try
                    {
                        JsonElement jsonElement = JsonSerializer.Deserialize<JsonElement>(value.Value.ToString());

                        if (jsonElement.ToString().Contains(":"))
                        {
                            //Limpia del elemento en formato Json datos sensibles
                            object dic = RedactBody(jsonElement.ToString());
                            bodyDictionary.Add(value.Key, JsonSerializer.Serialize(dic));
                        }
                        else
                            bodyDictionary.Add(value.Key, JsonSerializer.Serialize(jsonElement.ToString()));
                    }
                    catch { bodyDictionary.Add(value.Key, value.Value.ToString()); }
                }

                return bodyDictionary;
            }
            catch { return rawBody; }
        }
    }
}