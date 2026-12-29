using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveTripSearchStation2StationResponseDto : CommonPropertyResponseDto
    {
        public RetrieveTripSearchStation2StationResponse data { get; set; }
    }

    public class RetrieveTripSearchStation2StationResponse
    {
        public List<TripStation2StationResponse> Trip { get; set; }
        public ResultStatusStation2StationResponse ResultStatus { get; set; }
        public TechnicalMessagesStation2StationResponse TechnicalMessages { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public DateTime planRtTs { get; set; }
        public string requestId { get; set; }
        public string scrB { get; set; }
        public string scrF { get; set; }

        public string errorCode { get; set; }
        public string errorText { get; set; }
        public string internalErrorCode { get; set; }
    }

    public class BackgroundColorStation2StationResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class DestinationStation2StationResponse
    {
        public string name { get; set; }
        public string type { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public int alt { get; set; }
        public string time { get; set; }
        public string date { get; set; }
        public List<string> altId { get; set; }
        public string minimumChangeDuration { get; set; }
        public int? routeIdx { get; set; }
        public string prognosisType { get; set; }
    }

    public class ForegroundColorStation2StationResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class GisRefStation2StationResponse
    {
        public string @ref { get; set; }
    }

    public class GisRouteStation2StationResponse
    {
        public int dist { get; set; }
        public string durS { get; set; }
        public int dirGeo { get; set; }
    }

    public class IconStation2StationResponse
    {
        public ForegroundColorStation2StationResponse foregroundColor { get; set; }
        public BackgroundColorStation2StationResponse backgroundColor { get; set; }
        public string res { get; set; }
    }

    public class JourneyDetailStation2StationResponse
    {
        public string dayOfOperation { get; set; }
        public string @ref { get; set; }
    }

    public class JourneyDetailRefStation2StationResponse
    {
        public string @ref { get; set; }
    }

    public class LegStation2StationResponse
    {
        public OriginStation2StationResponse Origin { get; set; }
        public DestinationStation2StationResponse Destination { get; set; }
        public GisRefStation2StationResponse GisRef { get; set; }
        public GisRouteStation2StationResponse GisRoute { get; set; }
        public List<ProductStation2StationResponse> Product { get; set; }
        public string id { get; set; }
        public int idx { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string duration { get; set; }
        public int dist { get; set; }
        public JourneyDetailRefStation2StationResponse JourneyDetailRef { get; set; }
        public string JourneyStatus { get; set; }
        public PolylineGroupStation2StationResponse PolylineGroup { get; set; }
        public JourneyDetailStation2StationResponse JourneyDetail { get; set; }
        public string number { get; set; }
        public string category { get; set; }
        public bool? reachable { get; set; }
        public string waitingState { get; set; }
        public string direction { get; set; }
        public string directionFlag { get; set; }
        public string minimumChangeDuration { get; set; }
    }

    public class LegListStation2StationResponse
    {
        public List<LegStation2StationResponse> Leg { get; set; }
    }

    public class OperatorInfoStation2StationResponse
    {
        public string name { get; set; }
        public string nameS { get; set; }
        public string nameN { get; set; }
        public string nameL { get; set; }
        public string id { get; set; }
    }

    public class OriginStation2StationResponse
    {
        public string name { get; set; }
        public string type { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public int alt { get; set; }
        public string time { get; set; }
        public string date { get; set; }
        public List<string> altId { get; set; }
        public int? routeIdx { get; set; }
        public string prognosisType { get; set; }
        public string minimumChangeDuration { get; set; }
    }

    public class PolylineDescStation2StationResponse
    {
        public List<double> crd { get; set; }
        public bool delta { get; set; }
        public int dim { get; set; }
        public string crdEncYX { get; set; }
        public string crdEncS { get; set; }
    }

    public class PolylineGroupStation2StationResponse
    {
        public List<PolylineDescStation2StationResponse> polylineDesc { get; set; }
    }

    public class ProductStation2StationResponse
    {
        public IconStation2StationResponse icon { get; set; }
        public string name { get; set; }
        public string internalName { get; set; }
        public OperatorInfoStation2StationResponse operatorInfo { get; set; }
        public string displayNumber { get; set; }
        public string num { get; set; }
        public string line { get; set; }
        public string lineId { get; set; }
        public string catOut { get; set; }
        public string catIn { get; set; }
        public string catCode { get; set; }
        public string cls { get; set; }
        public string catOutS { get; set; }
        public string catOutL { get; set; }
        public string operatorCode { get; set; }
        public string @operator { get; set; }
        public string admin { get; set; }
        public string matchId { get; set; }
    }

    public class ResultStatusStation2StationResponse
    {
        public bool timeDiffCritical { get; set; }
    }

    public class ServiceDayStation2StationResponse
    {
        public string planningPeriodBegin { get; set; }
        public string planningPeriodEnd { get; set; }
        public string sDaysR { get; set; }
        public string sDaysI { get; set; }
        public string sDaysB { get; set; }
    }

    public class TechnicalMessageStation2StationResponse
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesStation2StationResponse
    {
        public List<TechnicalMessageStation2StationResponse> TechnicalMessage { get; set; }
    }

    public class TripStation2StationResponse
    {
        public OriginStation2StationResponse Origin { get; set; }
        public DestinationStation2StationResponse Destination { get; set; }
        public List<ServiceDayStation2StationResponse> ServiceDays { get; set; }
        public LegListStation2StationResponse LegList { get; set; }
        public string calculation { get; set; }
        public TripStatusStation2StationResponse TripStatus { get; set; }
        public int idx { get; set; }
        public string tripId { get; set; }
        public string ctxRecon { get; set; }
        public string duration { get; set; }
        public string rtDuration { get; set; }
        public string checksum { get; set; }
    }

    public class TripStatusStation2StationResponse
    {
        public int hintCode { get; set; }
    }

}





