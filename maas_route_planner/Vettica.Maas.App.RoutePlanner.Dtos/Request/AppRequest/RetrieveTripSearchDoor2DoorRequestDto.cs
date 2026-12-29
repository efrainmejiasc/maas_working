using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
     public  class RetrieveTripSearchDoor2DoorRequestDto  : CommonPropertyRequestDto
    {
        public string originCoordLong { get; set; }
        public string originCoordLat { get; set; }
        public string destCoordLong { get; set; }
        public string destCoordLat { get; set; }
        public string withFreq { get; set; }
        public string originWalk { get; set; }
        public string destWalk { get; set; }
        public string time { get; set; }
        public string operators { get; set; }

        public string poly { get; set; }
        public string polyEnc { get; set; }


        public string tripName { get; set; }
        public string tripAddress { get; set; }
        public string cognitoUserId { get; set; }




        public string ivOnly { get; set; }
        public string totalCar { get; set; }
        public string totalWalk { get; set; }
        public string totalBike { get; set; }
     
        public string originCoordName { get; set; }
        public string destCoordName { get; set; }
        [JsonIgnore]
        public string accessId { get; set; } // No Mapear
        public int tariff { get; set; }
        public string date { get; set; }
        public int searchForArrival { get; set; }
        public string groupFilter { get; set; }
        public string attributes { get; set; }
        public string products { get; set; }
        public int passlist { get; set; }
        public int changeTimePercent { get; set; }
        public int maxChange { get; set; }
        public int minChangeTime { get; set; }
        public string rtMode { get; set; } = "REALTIME";
        public string originId { get; set; }
        public string destId { get; set; }
        public int addChangeTime { get; set; }
    }
}
