using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response;

namespace Vettica.Maas.App.RoutePlanner.Business.IBusiness
{
    public interface IHafasRetrieveTripSearchDoor2DoorBusiness
    {
        Task<HafasRetrieveTripSearchDoor2DoorResponseDto> HafasRetrieveTripSearchDoor2DoorAsync(RetrieveTripSearchDoor2DoorRequestDto model, int rpclientId);
    }
}
