using System.Reflection;
using Vettica.Maas.App.BankCo.Constants.SectionClass;

namespace Vettica.Maas.App.BankCo.Common.Application
{
    public class RetrieveScope
    {
        public static string GetPropertyNameForValue(BankColombiaApiScopeSettings settings, string targetValue)
        {
            Type type = typeof(BankColombiaApiScopeSettings);
            PropertyInfo[] properties = type.GetProperties();

            foreach (var property in properties)
            {
                string propertyValue = property.GetValue(settings)?.ToString();
                if (string.Equals(propertyValue, targetValue, StringComparison.OrdinalIgnoreCase))
                {
                    return property.Name;
                }
            }

            throw new Exception("No se encontro la propiedad BankColombia Api Scope Settings"); ; 
        }
    }
}
