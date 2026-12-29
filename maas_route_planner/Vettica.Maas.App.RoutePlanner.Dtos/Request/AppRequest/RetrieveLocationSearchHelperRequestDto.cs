using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class RetrieveLocationSearchHelperRequestDto : CommonPropertyRequestDto
    {
        public string input { get; set; }
        public string withProducts { get; set; }
        public string type { get; set; }
        public string maxNo { get; set; }
    }
}
