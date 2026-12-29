using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Business.IBusiness
{
    public  interface IDeleteCustomerFavoritePlaceBusiness
    {
        Task<CommonPropertyResponseDto> DeleteCustomerFavoritePlaceAsync(DeleteCustomerFavoritePlaceRequestDto model);
    }
}
