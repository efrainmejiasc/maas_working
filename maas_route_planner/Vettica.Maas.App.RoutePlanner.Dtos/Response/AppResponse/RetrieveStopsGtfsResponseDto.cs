using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse
{
    public class RetrieveStopsGtfsResponseDto : CommonPropertyResponseDto
    {
       public List<StopsResponse> data { get; set; }
    }

    public class StopsResponse
    {
        public string locationType { get; set; }
        public string parentStation { get; set; }
        public string stopCode { get; set; }
        public string stopId { get; set; }
        public string stopLat { get; set; }
        public string stopLon { get; set; }
        public string stopName { get; set; }
        public string wheelchairBoarding { get; set; }
        public string zoneId { get; set; }
    }
}
