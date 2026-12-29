using Microsoft.Extensions.Logging;

namespace Vettica.Maas.App.RoutePlanner.Common.Application;

public static class AppLoggerExtensions
{
    public static void ApiLog(this ILogger logger, int statusCode, string context, string message, object data = null, Exception ex = null)
    {
        var logLevel = statusCode >= 500 ? LogLevel.Error : (statusCode >= 400 ? LogLevel.Warning : LogLevel.Information);

        // Creamos un array de KeyValuePairs. Esto es lo que el formateador JSON nativo ama.
        var logState = new List<KeyValuePair<string, object>>
        {
            new("Context", context),
            new("ApiMessage", message),
            new("StatusCode", statusCode)
        };

        if (data != null)
        {
            // Nota: El formateador nativo puede no serializar objetos complejos anidados perfectamente
            // a menos que uses System.Text.Json dentro, pero aquí lo pasamos como objeto.
            logState.Add(new("Data", data));
        }

        // Pasamos el estado directamente
        logger.Log(
            logLevel,
            new EventId(0),
            logState, // <--- Aquí pasamos el objeto estructurado, NO un string
            ex,
            (state, exception) => message // El mensaje de texto plano para fallback
        );
    }
}