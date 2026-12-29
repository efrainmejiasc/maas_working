using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveJourneyDetailResponseDto : CommonPropertyResponseDto
    {
        public HafasRetrieveJourneyDetailStringResponseDto data { get; set; }
        public HafasRetrieveJourneyDetailObjectResponseDto data2 { get; set; }
        public int  resolvedDataType { get; set; }
    }
}
