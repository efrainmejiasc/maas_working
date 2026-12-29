using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response;

namespace Vettica.Maas.App.RoutePlanner.Business.IBusiness
{
    public interface IHafasRetrieveTripSearchDoor2DoorIndividualBusiness
    {
        Task<HafasRetrieveTripSearchDoor2DoorIndividualResponseDto> HafasRetrieveTripSearchDoor2DoorIndividualAsync(RetrieveTripSearchDoor2DoorIndividualRequestDto model);
    }
}
