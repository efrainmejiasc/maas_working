using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Business.IBusiness
{
    public  interface IRetrieveCustomerTripBusiness
    {
        Task<RetrieveCustomerTripResponseDto> RetrieveCustomerTripAsync(string cognitoUserId, int rpclientId);
    }
}
