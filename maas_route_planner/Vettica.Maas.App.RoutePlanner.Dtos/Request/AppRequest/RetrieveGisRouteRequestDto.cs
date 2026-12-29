using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class RetrieveGisRouteRequestDto : CommonPropertyRequestDto
    {
        public string ctx { get; set; }
        public string poly { get; set; }
        public string polyEnc { get; set; } 
        public string cognitoUserId { get; set; }
    }
}
