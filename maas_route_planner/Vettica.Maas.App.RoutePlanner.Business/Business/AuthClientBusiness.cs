using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.IRepositories;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.ModelContext;

namespace Vettica.Maas.App.RoutePlanner.Business.Business
{
    public class AuthClientBusiness : IAuthClientBusiness
    {
        private readonly IAplicationRepository _aplicationRepository;
        public AuthClientBusiness(IAplicationRepository aplicationRepository)
        {
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<bool> AuthClientBusinessAsync(string clientId, string clientSecret)
        {
            Expression<Func<RPClient, bool>> ex = e => e.ClientId == clientId && e.ClientSecret == clientSecret && e.Enabled;
            var objAllyClient = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);

            return objAllyClient != null ? true : false;
        }


        public async Task<RPClient> AuthAllyClientBusinessAsync(string clientId, string clientSecret)
        {
            Expression<Func<RPClient, bool>> ex = e => e.ClientId == clientId && e.ClientSecret == clientSecret && e.Enabled;
            var objAllyClient = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);

            return objAllyClient;
        }


        public async Task<RPClient> AuthAllyClientBusinessAsync(string allyName)
        {
            Expression<Func<RPClient, bool>> ex = e => e.Name == allyName && e.Enabled;
            var objAllyClient = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);

            return objAllyClient;
        }
    }
}
