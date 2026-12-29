using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface IRetrieveNameAllyApiKey
    {
        string GetApiKeyNameAlly(string api_key);
        List<string> GetAllyNames();
    }
}
