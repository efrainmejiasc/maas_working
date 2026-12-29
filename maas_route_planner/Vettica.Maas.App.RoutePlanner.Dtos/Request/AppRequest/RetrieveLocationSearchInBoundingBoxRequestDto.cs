using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class RetrieveLocationSearchInBoundingBoxRequestDto : CommonPropertyRequestDto
    {
        public string llLon { get; set; }
        public string llLat { get; set; }
        public string urLon { get; set; }
        public string urLat { get; set; }
        public string positionMode { get; set; }
        public string maxNo { get; set; }
    }
}
