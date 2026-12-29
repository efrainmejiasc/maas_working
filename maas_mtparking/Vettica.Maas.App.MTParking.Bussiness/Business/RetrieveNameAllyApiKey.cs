using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class RetrieveNameAllyApiKey : IRetrieveNameAllyApiKey
    {
        private readonly MaasAuthSettings _maasAuthSettings;
        public  RetrieveNameAllyApiKey (MaasAuthSettings maasAuthSettings)
        {
            this._maasAuthSettings = maasAuthSettings;
        }

        public string GetApiKeyNameAlly(string api_key)
        {
            var properties = typeof(MaasAuthSettings).GetProperties();

            foreach (var property in properties)
            {
                var value = property.GetValue(_maasAuthSettings) as string;
                if (!string.IsNullOrEmpty(value) && value.Equals(api_key, StringComparison.OrdinalIgnoreCase))
                {
                    var nameParts = property.Name.Split('_').ToList();
                    if (nameParts.Count == 2)
                        return nameParts[1];

                    throw new ArgumentException($"Property name '{property.Name}' is not in the expected format 'ApiKeyTo_NAMEALLY'.", nameof(api_key));
                }
            }

            return null;
        }

        public List<string> GetAllyNames()
        {
            return typeof(MaasAuthSettings).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                           .Where(p => p.Name.StartsWith("ApiKeyTo_"))
                                           .Select(p => p.Name.Substring("ApiKeyTo_".Length))
                                           .ToList();
        }
    }

}

