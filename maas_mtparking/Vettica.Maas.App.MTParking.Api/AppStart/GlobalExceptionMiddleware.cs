using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata;
using System.Text.Json;
using Vettica.Maas.App.MTParking.Bussiness.Business;
using Vettica.Maas.App.MTParking.Common.Application;

namespace Vettica.Maas.App.MTParking.Api.AppStart
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(ILogger<GlobalExceptionMiddleware> _logger,RequestDelegate next)
        {
            this._next = next;
            this._logger = _logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var controllerName = context.GetRouteValue("controller")?.ToString() ?? "UnknownController";
            var actionName = context.GetRouteValue("action")?.ToString() ?? "UnknownAction";

            // Guardar el stream original para poder leer la respuesta
            var originalBodyStream = context.Response.Body;
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            try
            {
                await _next(context);
            }
            finally
            {
                context.Response.Body.Seek(0, SeekOrigin.Begin);
                var responseContent = await new StreamReader(context.Response.Body).ReadToEndAsync();
                context.Response.Body.Seek(0, SeekOrigin.Begin);

                if (context.Response.StatusCode >= 500 && !string.IsNullOrEmpty(responseContent))
                {
                    string logMessage = $"HTTP 500,{controllerName}/{actionName},";
                    if (responseContent.Contains("INTERNAL SERVER ERROR:"))
                    {
                        var cleanContent = responseContent.Trim('"').Replace("\\u0022", "\"");
                        logMessage += $"{cleanContent}";
                    }
                    else
                    {
                        using (JsonDocument doc = JsonDocument.Parse(responseContent))
                        {
                            JsonElement root = doc.RootElement;
                            if (root.TryGetProperty("moreInformation", out JsonElement info))
                                logMessage += $"{info.GetString()}";
                        }
                    }

                    this._logger.LogError(logMessage);
                }

                await responseBody.CopyToAsync(originalBodyStream);
            }
        }
    }
}


