using Microsoft.Extensions.Configuration;
using System.Reflection;

namespace Vettica.Maas.App.BankCo.Constants.Settings
{
    public class EnvironmentSettings
    {
        public virtual string Name => GetType().Name.Replace("Settings", string.Empty);
        protected EnvironmentSettings(IConfiguration configuration)
        {
            configuration.GetSection(Name).Bind(this);
            var properties = GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);

            // Accede a todas las propiedades públicas de la clase
            foreach (var propertyInfo in properties)
            {
                if (propertyInfo.CanWrite)
                {
                    // Obtiene el valor actual de la propiedad
                    var currentValue = propertyInfo.GetValue(this) as string;

                    // Verifica si el valor comienza con $( y termina con )
                    if (!string.IsNullOrEmpty(currentValue) && currentValue.StartsWith("$(") && currentValue.EndsWith(")"))
                    {
                        // Obtiene el nombre de la variable de entorno
                        var envVariableName = currentValue.Substring(2, currentValue.Length - 3);

                        // Obtiene el valor de la variable de entorno utilizando IConfiguration
                        var envValue = Environment.GetEnvironmentVariable(envVariableName);

                        // Si se encuentra un valor de variable de entorno, actualiza la propiedad
                        if (!string.IsNullOrEmpty(envValue))
                        {
                            propertyInfo.SetValue(this, envValue);
                        }
                    }
                }
            }
        }
    }
}
