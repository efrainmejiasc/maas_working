using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class RetrieveTripSearchStation2StationRequestDto :CommonPropertyRequestDto
    {
        public int originId { get; set; }
        public int destId { get; set; }
        public string time { get; set; }
        public int maxChange { get; set; }
        public int withFreq { get; set; }

        [JsonIgnore]
        public string accessId { get; set; }
        public string poly { get; set; }
        public string polyEnc { get; set; }
    }
}
