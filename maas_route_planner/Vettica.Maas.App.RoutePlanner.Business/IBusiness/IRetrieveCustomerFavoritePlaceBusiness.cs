using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.ModelContext;
using Vettica.Maas.App.RoutePlanner.Dtos.Request;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Business.IBusiness
{
    public interface IRetrieveCustomerFavoritePlaceBusiness
    {
        Task<RetrieveCustomerFavoritePlaceResponseDto> RetrieveCustomerFavoritePlaceAsync(string cognitoUserId, int rpClientId);
    }
}
