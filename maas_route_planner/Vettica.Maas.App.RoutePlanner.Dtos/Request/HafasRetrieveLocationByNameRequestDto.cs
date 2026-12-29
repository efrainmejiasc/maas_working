using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request
{
    public class HafasRetrieveLocationByNameRequestDto : CommonPropertyRequestDto
    {
        public string input { get; set; }
        public string withProducts { get; set; }
        public string type { get; set; }
        public string r { get; set; }
        public string maxNo { get; set; }
        public string products { get; set; }
        public string sattributes { get; set; }
    }
}
