using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveLocationSearchHelperResponseDto : CommonPropertyResponseDto
    {
        public RetrieveLocationSearchHelperResponse data { get; set; }
    }

    public class RetrieveLocationSearchHelperResponse
    {
        public List<StopLocationOrCoordLocationSearchHelperResponse> stopLocationOrCoordLocation { get; set; }
        public TechnicalMessagesSearchHelperResponse TechnicalMessages { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public string requestId { get; set; }

        public string errorCode { get; set; }
        public string errorText { get; set; }
        public string internalErrorCode { get; set; }
    }

    public class CoordLocationSearchHelperResponse
    {
        public IconSearchHelperResponse icon { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public int alt { get; set; }
    }

    public class IconSearchHelperResponse
    {
        public string res { get; set; }
    }


    public class StopLocationSearchHelperResponse
    {
        public List<string> altId { get; set; }
        public int timezoneOffset { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public string name { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public int weight { get; set; }
        public int products { get; set; }
        public string minimumChangeDuration { get; set; }
    }

    public class StopLocationOrCoordLocationSearchHelperResponse
    {
        public StopLocationSearchHelperResponse StopLocation { get; set; }
        public CoordLocationSearchHelperResponse CoordLocation { get; set; }
    }

    public class TechnicalMessageSearchHelperResponse
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesSearchHelperResponse
    {
        public List<TechnicalMessageSearchHelperResponse> TechnicalMessage { get; set; }
    }


}
