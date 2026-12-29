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
    public class HttpLoggingHandler : DelegatingHandler
    {
        private readonly ILogger<HttpLoggingHandler> _logger;
        public HttpLoggingHandler(ILogger<HttpLoggingHandler> logger) => _logger = logger;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var startTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var method = request.Method.Method.ToUpper();
            var path = request.RequestUri?.AbsolutePath ?? "";
            var query = System.Web.HttpUtility.ParseQueryString(request.RequestUri?.Query ?? "")
                                .Cast<string>()
                                .ToDictionary(k => k, k =>
                                    (object?)System.Web.HttpUtility.ParseQueryString(
                                        request.RequestUri!.Query)[k]);

            HttpResponseMessage? response = null;
            Exception? networkError = null;
            try { response = await base.SendAsync(request, cancellationToken); }
            catch (Exception ex) { networkError = ex; }

            var duration = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - startTime;

            if (networkError is not null)
            {
                using (LogContext.PushProperty("requestId", RequestIdMiddleware.Current))
                using (LogContext.PushProperty("direction", "outgoing"))
                using (LogContext.PushProperty("req", new
                {
                    method,
                    url = path,
                    query,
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

            using (LogContext.PushProperty("requestId", RequestIdMiddleware.Current))
            using (LogContext.PushProperty("direction", "outgoing"))
            using (LogContext.PushProperty("req", new
            {
                method,
                url = path,
                query,
                headers = new { host = request.RequestUri?.Host }
            }, true))

            using (LogContext.PushProperty("res", new
            {
                statusCode,
                headers = response.Headers.ToDictionary(h => h.Key,
                              h => (object?)string.Join(", ", h.Value)),
                body = RedactBody(response.Content.ReadAsStringAsync().Result)
            }, true))
            using (LogContext.PushProperty("responseTime", duration))
            {
                var msg = $"{method} {path} completed";
                if (statusCode >= 400) _logger.LogError(msg);
                else _logger.LogInformation(msg);
            }

            return response;
        }

        private static object RedactBody(string rawBody)
        {
            try
            {
                Dictionary<string, JsonElement> dict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(rawBody) ?? new Dictionary<string, JsonElement>();

                foreach (var key in new[] { "password", "token", "user_id", "client_id", "token_type", "access_token" })
                    if (dict.ContainsKey(key))
                        dict[key] = JsonSerializer.SerializeToElement("[REDACTED]");


                Dictionary<string, object> bodyDictionary = new Dictionary<string, object>();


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