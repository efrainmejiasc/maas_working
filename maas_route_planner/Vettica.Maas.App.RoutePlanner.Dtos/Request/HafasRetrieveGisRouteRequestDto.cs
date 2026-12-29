using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request
{
    public class HafasRetrieveGisRouteRequestDto : CommonPropertyRequestDto
    {
        public string ctx { get; set; }
        public string poly { get; set; }
        public string polyEnc { get; set; }
    }
}
