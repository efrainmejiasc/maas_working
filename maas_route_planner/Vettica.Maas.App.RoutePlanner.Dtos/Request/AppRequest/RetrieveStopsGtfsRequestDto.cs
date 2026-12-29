using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class RetrieveStopsGtfsRequestDto
    {
        public int location_type { get; set; }
        public string stop_description { get; set; }
        public int maxNum { get; set; }
        public string cognitoUserId { get; set; }
        public string stop_id { get; set; }
    }
}
