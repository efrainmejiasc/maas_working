using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class RetrieveArrivalBoardRequestDto: CommonPropertyRequestDto
    {
        public int id { get; set; }              
        public string date { get; set; }         
        public string time { get; set; }         
        public string maxJourneys { get; set; }
        public string type { get; } = "ARR";
        public string lines { get; set; }
    }
}
