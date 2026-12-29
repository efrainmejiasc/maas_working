using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request
{
    public class HafasRetrieveJourneyDetailRequestDto : CommonPropertyRequestDto
    {
        public string id { get; set; }
        public string poly { get; set; }
        public string polyEnc { get; set; }

        [JsonIgnore]
        public string accessId { get; set; }
    }
}
