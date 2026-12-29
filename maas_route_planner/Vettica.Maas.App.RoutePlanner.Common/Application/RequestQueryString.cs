using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Vettica.Maas.App.RoutePlanner.Common.Application
{
    public  class RequestQueryString
    {

        public static string CreateQueryString<TInput, TOutput>(TInput input, TOutput output)
        {
            var inputProperties = typeof(TInput).GetProperties();
            var outputProperties = typeof(TOutput).GetProperties();

            var queryParams = new List<string>();

            foreach (var outputProp in outputProperties)
            {
                var inputProp = inputProperties.FirstOrDefault(p => p.Name.Equals(outputProp.Name, StringComparison.OrdinalIgnoreCase));
                if (inputProp != null)
                {
                    var value = inputProp.GetValue(input, null)?.ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        // Verificar si es necesario codificar
                        if (outputProp.Name.Equals("id", StringComparison.OrdinalIgnoreCase) || 
                            outputProp.Name.Equals("ctx", StringComparison.OrdinalIgnoreCase) ||
                            outputProp.Name.Equals("jid", StringComparison.OrdinalIgnoreCase)||
                            outputProp.Name.Equals("input", StringComparison.OrdinalIgnoreCase)||
                            outputProp.Name.Equals("time", StringComparison.OrdinalIgnoreCase))
                        {
                            if (value == Uri.UnescapeDataString(value))
                                value = Uri.EscapeDataString(value);
                        }
                        queryParams.Add($"{outputProp.Name}={value}");
                    }
                }
            }

            // return "?" + string.Join("&", queryParams);
            return queryParams.Any() ? "?" + string.Join("&", queryParams) : string.Empty;
        }


        public static string CreateQueryStringNotZero<TInput, TOutput>(TInput input, TOutput output)
        {
            var inputProperties = typeof(TInput).GetProperties();
            var outputProperties = typeof(TOutput).GetProperties();

            var queryParams = new List<string>();

            foreach (var outputProp in outputProperties)
            {
                var inputProp = inputProperties.FirstOrDefault(p =>
                    p.Name.Equals(outputProp.Name, StringComparison.OrdinalIgnoreCase));

                if (inputProp != null)
                {
                    var value = inputProp.GetValue(input);

                    // Excluir valores null, 0, o string vacío
                    if (value == null)
                        continue;

                    // Para números: excluir 0
                    if (value is int intValue && intValue == 0)
                        continue;
                    if (value is long longValue && longValue == 0)
                        continue;
                    if (value is decimal decimalValue && decimalValue == 0)
                        continue;
                    if (value is float floatValue && floatValue == 0)
                        continue;
                    if (value is double doubleValue && doubleValue == 0)
                        continue;
                    if (value is short shortValue && shortValue == 0)
                        continue;

                    // Para booleanos: puedes decidir si incluir false o no
                    // if (value is bool boolValue && !boolValue) continue;

                    // Para strings: excluir vacíos o whitespace
                    if (value is string stringValue && string.IsNullOrWhiteSpace(stringValue))
                        continue;

                    // Para otros tipos que podrían tener valor "0"
                    if (value is byte byteValue && byteValue == 0)
                        continue;

                    var stringValueToAdd = value.ToString();
                    if (string.IsNullOrWhiteSpace(stringValueToAdd))
                        continue;

                    // Verificar si es necesario codificar
                    if (outputProp.Name.Equals("id", StringComparison.OrdinalIgnoreCase) ||
                        outputProp.Name.Equals("ctx", StringComparison.OrdinalIgnoreCase) ||
                        outputProp.Name.Equals("jid", StringComparison.OrdinalIgnoreCase) ||
                        outputProp.Name.Equals("input", StringComparison.OrdinalIgnoreCase) ||
                        outputProp.Name.Equals("time", StringComparison.OrdinalIgnoreCase))
                    {
                        if (stringValueToAdd == Uri.UnescapeDataString(stringValueToAdd))
                            stringValueToAdd = Uri.EscapeDataString(stringValueToAdd);
                    }

                    queryParams.Add($"{outputProp.Name}={stringValueToAdd}");
                }
            }

            return queryParams.Any() ? "?" + string.Join("&", queryParams) : string.Empty;
        }


    }
}