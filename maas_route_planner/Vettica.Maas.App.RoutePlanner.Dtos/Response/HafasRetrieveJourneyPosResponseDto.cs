using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveJourneyPosResponseDto : CommonPropertyResponseDto
    {
      public RetrieveJourneyPosResponse data { get; set; }

    }

    public class RetrieveJourneyPosResponse
    {
        public List<JourneyJourneyPosResponse> Journey { get; set; }
        public TechnicalMessagesJourneyPosResponse TechnicalMessages { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public DateTime? planRtTs { get; set; }
        public string requestId { get; set; }
        public string planningPeriodBegin { get; set; }
        public string planningPeriodEnd { get; set; }
    }
    public class BackgroundColorJourneyPosResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class ForegroundColorJourneyPosResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class IconJourneyPosResponse
    {
        public ForegroundColorJourneyPosResponse foregroundColor { get; set; }
        public BackgroundColorJourneyPosResponse backgroundColor { get; set; }
        public string res { get; set; }
    }

    public class JourneyJourneyPosResponse
    {
        public StopsJourneyPosResponse Stops { get; set; }
        public JourneyDetailRefJourneyPosResponse JourneyDetailRef { get; set; }
        public ProductJourneyPosResponse Product { get; set; }
        public JourneyPathJourneyPosResponse JourneyPath { get; set; }
        public string name { get; set; }
        public string direction { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public string trainCategory { get; set; }
    }

    public class JourneyDetailRefJourneyPosResponse
    {
        public string @ref { get; set; }
    }

    public class JourneyPathJourneyPosResponse
    {
        public List<JourneyPathItemJourneyPosResponse> JourneyPathItem { get; set; }
        public List<LocationJourneyPosResponse> Location { get; set; }
        public PolylineGroupJourneyPosResponse PolylineGroup { get; set; }
    }

    public class JourneyPathItemJourneyPosResponse
    {
        public int progressInTime { get; set; }
        public int progressInPercent { get; set; }
        public int progressAbs { get; set; }
        public string fromLocationId { get; set; }
        public string toLocationId { get; set; }
        public int dirGeo { get; set; }
        public string state { get; set; }
    }

    public class LocationJourneyPosResponse
    {
        public List<string> altId { get; set; }
        public string name { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public bool entry { get; set; }
        public string minimumChangeDuration { get; set; }
    }

    public class PolylineDescJourneyPosResponse
    {
        public bool delta { get; set; }
        public int dim { get; set; }
        public string crdEncYX { get; set; }
        public string crdEncS { get; set; }
    }

    public class PolylineGroupJourneyPosResponse
    {
        public List<PolylineDescJourneyPosResponse> polylineDesc { get; set; }
    }

    public class ProductJourneyPosResponse
    {
        public IconJourneyPosResponse icon { get; set; }
        public OperatorInfoJourneyPosResponse operatorInfo { get; set; }
        public string name { get; set; }
        public string internalName { get; set; }
        public string line { get; set; }
        public string lineId { get; set; }
        public string catOut { get; set; }
        public string catCode { get; set; }
        public string cls { get; set; }
        public string catOutS { get; set; }
        public string catOutL { get; set; }
        public string operatorCode { get; set; }
        public string @operator { get; set; }
        public string matchId { get; set; }
    }

    public class StopJourneyPosResponse
    {
        public List<string> altId { get; set; }
        public string name { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public string depTime { get; set; }
        public string depDate { get; set; }
        public bool boarding { get; set; }
        public bool rtBoarding { get; set; }
        public string minimumChangeDuration { get; set; }
        public string arrTime { get; set; }
        public string arrDate { get; set; }
        public string rtDepTime { get; set; }
        public string rtDepDate { get; set; }
        public int? rtDepTz { get; set; }
        public string rtArrTime { get; set; }
        public string rtArrDate { get; set; }
        public int? rtArrTz { get; set; }
        public bool? alighting { get; set; }
        public bool? rtAlighting { get; set; }
        public bool? entry { get; set; }

    }

    public class StopsJourneyPosResponse
    {
        public List<StopJourneyPosResponse> Stop { get; set; }
    }

    public class TechnicalMessageJourneyPosResponse
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesJourneyPosResponse
    {
        public List<TechnicalMessageJourneyPosResponse> TechnicalMessage { get; set; }
    }

    public class OperatorInfoJourneyPosResponse
    {
        public string name { get; set; }
        public string nameS { get; set; }
        public string nameN { get; set; }
        public string nameL { get; set; }
        public string id { get; set; }
        public string url { get; set; }
    }
}
