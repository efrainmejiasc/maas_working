using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class RetrieveCustomerStatusBusiness : IRetrieveCustomerStatusBusiness
    {
        private readonly IAplicationRepository _aplicationRepository;
        public RetrieveCustomerStatusBusiness(IAplicationRepository aplicationRepositor)
        {
           this._aplicationRepository  = aplicationRepositor;
        }

        public async Task <bool> RetrieveCustomerStatusBusinessAsync(string cognitoUserId)
        {
            var userMaasApp = await GetUserMaasAppAsync(cognitoUserId);
            if(userMaasApp == null)
                return false;

            var blockUser  = await GetBlockUserAsync(userMaasApp.PkUserId);
            if (blockUser == null)
                return true;
            else if (blockUser.AllBlocked)
                return false;

                return true;
        }


        private async Task<UserMaasApp> GetUserMaasAppAsync (string cognitoUserId)
        {
            var guidCognitoUserId = Guid.Parse(cognitoUserId);
            Expression<Func<UserMaasApp, bool>> um = e => e.CognitoUserId == guidCognitoUserId;
            var userMaasAppClient = await this._aplicationRepository.GetLastFirstOrDefaultAsync(um);

            return userMaasAppClient;
        }

        private async Task<BlockUsers> GetBlockUserAsync(long PkUserId)
        {
            Expression<Func<BlockUsers, bool>> um = e => e.UserId == PkUserId;
            var blockUser = await this._aplicationRepository.GetFirstOrDefaultAsync(um);

            return blockUser;
        }
    }
}
