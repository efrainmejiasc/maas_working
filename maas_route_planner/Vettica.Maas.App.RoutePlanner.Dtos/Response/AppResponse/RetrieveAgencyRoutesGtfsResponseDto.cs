using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse
{
    public class RetrieveAgencyRoutesGtfsResponseDto : CommonPropertyResponseDto
    {
        public List<AgencyRoutesResponse> data { get; set; }
    }

    public class AgencyRoutesResponse
    {
        public int agencyId { get; set; }
        public string agencyName { get; set; }
        public RouteResponse route { get; set; }
    }

    public class AgencyResponse
    {
        public int agency_id { get; set; }
        public string agency_name { get; set; }
        public string agency_url { get; set; }
        public string agency_timezone { get; set; }
        public string agency_lang { get; set; }
        public string agency_phone { get; set; }
        public string agency_fare_url { get; set; }
    }

    public class RouteResponse
    {
        public int agency_id { get; set; }
        public string route_color { get; set; }
        public string route_id { get; set; }
        public string route_long_name { get; set; }
        public string route_short_name { get; set; }
        public string route_text_color { get; set; }
        public int route_type { get; set; }
    }
}
