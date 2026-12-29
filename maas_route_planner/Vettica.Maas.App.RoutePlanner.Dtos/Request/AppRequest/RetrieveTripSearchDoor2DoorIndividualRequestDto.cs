using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class RetrieveTripSearchDoor2DoorIndividualRequestDto: CommonPropertyRequestDto
    {
        public string originCoordLong { get; set; }
        public string originCoordLat { get; set; }
        public string destCoordLong { get; set; }
        public string destCoordLat { get; set; }
        public string ivOnly { get; set; }
        public string totalCar { get; set; }
        public string totalWalk { get; set; }

        public string poly { get; set; }
        public string polyEnc { get; set; }

        public string operators { get; set; }
    }
}
