using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveLocationSearchInBoundingBoxResponseDto :CommonPropertyResponseDto
    {
        public RetrieveLocationSearchInBoundingBox data { get; set; }
    }

    public class RetrieveLocationSearchInBoundingBox
    {
        public List<StopLocationOrCoordLocationLocationSearchInBoundingBox> stopLocationOrCoordLocation { get; set; }
        public TechnicalMessagesLocationSearchInBoundingBox TechnicalMessages { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public string requestId { get; set; }


        public string errorCode { get; set; }
        public string errorText { get; set; }
        public string internalErrorCode { get; set; }
    }

    public class IconLocationSearchInBoundingBox
    {
        public string res { get; set; }
    }

    public class ProductAtStopLocationSearchInBoundingBox
    {
        public IconLocationSearchInBoundingBox icon { get; set; }
        public string cls { get; set; }
    }

    public class StopLocationLocationSearchInBoundingBox
    {
        public List<ProductAtStopLocationSearchInBoundingBox> productAtStop { get; set; }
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

    public class StopLocationOrCoordLocationLocationSearchInBoundingBox
    {
        public StopLocationLocationSearchInBoundingBox StopLocation { get; set; }
    }

    public class TechnicalMessageLocationSearchInBoundingBox
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesLocationSearchInBoundingBox
    {
        public List<TechnicalMessageLocationSearchInBoundingBox> TechnicalMessage { get; set; }
    }

}
