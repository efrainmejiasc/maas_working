using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class RetrieveAgencyRoutesGtfsRequestDto
    {
        public string route_description { get; set; }
        public int route_type { get; set; }
        public int maxNum { get; set; }
        public string cognitoUserId { get; set; }
        public string route_id { get; set; }
    }
}
