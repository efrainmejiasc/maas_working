using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class RetrieveDepartureBoardRequestDto : CommonPropertyRequestDto
    {
        public long id { get; set; }
        public string time { get; set; }
        public string  passList { get; set; }
        public string date { get; set; } 
        public string maxJourneys { get; set; }
        public string type { get; } = "DEP"; 

        [JsonIgnore]
        public string accessId { get; set; }
    }
}
