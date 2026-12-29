using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class RetrieveLocationSearchNearbyRequestDto : CommonPropertyRequestDto
    {
        public string originCoordLong { get; set; }
        public string originCoordLat { get; set; }
        public string maxNo { get; set; }
        public string type { get; set; }
        public string r { get; set; }
        public string sattributes { get; set; }
    }
}
