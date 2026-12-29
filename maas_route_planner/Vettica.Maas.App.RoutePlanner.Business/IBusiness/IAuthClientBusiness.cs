using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.ModelContext;

namespace Vettica.Maas.App.RoutePlanner.Business.IBusiness
{
    public interface IAuthClientBusiness
    {
        Task<RPClient> AuthAllyClientBusinessAsync(string allyName);
        Task<bool> AuthClientBusinessAsync(string clientId, string clientSecret);
        Task<RPClient> AuthAllyClientBusinessAsync(string clientId, string clientSecret);
    }
}
