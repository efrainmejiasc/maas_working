using System.Reflection.Metadata;
using System.Text.Json;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;


namespace Vettica.Maas.App.PWPaymentsCard.Api.AppStart
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            this._next = next;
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

                if (context.Response.StatusCode >= 300 && !string.IsNullOrEmpty(responseContent))
                {
                    string logMessage = $"HTTP {context.Response.StatusCode},{controllerName}/{actionName},";

                    using (JsonDocument doc = JsonDocument.Parse(responseContent))
                    {
                        JsonElement root = doc.RootElement;
                        if (root.TryGetProperty("httpMessage", out JsonElement info))
                            logMessage += $"{info.GetString()}";
                    }

                }
                await responseBody.CopyToAsync(originalBodyStream);
            }
        }
    }
}
