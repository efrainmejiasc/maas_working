using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveTripSearchDoor2DoorResponseDto : CommonPropertyResponseDto
    {
        public  RetrieveTripSearchDoor2DoorResponse data { get;set; }
    }

    public class RetrieveTripSearchDoor2DoorResponse
    {
        public List<TripTripSearchDoor2DoorResponse> Trip { get; set; }
        public ResultStatusTripSearchDoor2DoorResponse ResultStatus { get; set; }
        public TechnicalMessagesTripSearchDoor2DoorResponse TechnicalMessages { get; set; }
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
    public class BackgroundColorTripSearchDoor2DoorResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class DestinationTripSearchDoor2DoorResponse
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
        public NotesTripSearchDoor2DoorResponse Notes { get; set; }
        public List<string> altId { get; set; }
        public string minimumChangeDuration { get; set; }
        public int? routeIdx { get; set; }
        public string prognosisType { get; set; }
        public List<string> mainMastAltId { get; set; }
        public MainMastTripSearchDoor2DoorResponse mainMast { get; set; }
        public bool? hasMainMast { get; set; }
        public string mainMastId { get; set; }
        public string mainMastExtId { get; set; }
        public double? mainMastLon { get; set; }
        public double? mainMastLat { get; set; }
        public bool? entry { get; set; }
        public int tz { get; set; }
    }

    public class FareItemTripSearchDoor2DoorResponse
    {
        public string name { get; set; }
        public int price { get; set; }
        public string cur { get; set; }
    }

    public class FareSetItemTripSearchDoor2DoorResponse
    {
        public List<FareItemTripSearchDoor2DoorResponse> fareItem { get; set; }
        public string name { get; set; }
        public string fromLegId { get; set; }
        public string toLegId { get; set; }
    }

    public class ForegroundColorTripSearchDoor2DoorResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class FreqTripSearchDoor2DoorResponse
    {
        public int waitMinimum { get; set; }
        public int waitMaximum { get; set; }
        public int alternativeCount { get; set; }
    }

    public class GisRefTripSearchDoor2DoorResponse
    {
        public string @ref { get; set; }
    }

    public class GisRouteTripSearchDoor2DoorResponse
    {
        public int dist { get; set; }
        public string durS { get; set; }
        public int dirGeo { get; set; }
        public PolylineGroupTripSearchDoor2DoorResponse polylineGroup { get; set; }

    }

    public class IconTripSearchDoor2DoorResponse
    {
        public ForegroundColorTripSearchDoor2DoorResponse foregroundColor { get; set; }
        public BackgroundColorTripSearchDoor2DoorResponse backgroundColor { get; set; }
        public string res { get; set; }
    }

    public class JourneyDetailTripSearchDoor2DoorResponse
    {
        public string dayOfOperation { get; set; }
        public string @ref { get; set; }
    }

    public class JourneyDetailRefTripSearchDoor2DoorResponse
    {
        public string @ref { get; set; }
    }

    public class LegTripSearchDoor2DoorResponse
    {
        public OriginTripSearchDoor2DoorResponse Origin { get; set; }
        public DestinationTripSearchDoor2DoorResponse Destination { get; set; }
        public GisRefTripSearchDoor2DoorResponse GisRef { get; set; }
        public GisRouteTripSearchDoor2DoorResponse GisRoute { get; set; }
        public List<ProductTripSearchDoor2DoorResponse> Product { get; set; }
        public string id { get; set; }
        public int idx { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string duration { get; set; }
        public int dist { get; set; }
        public JourneyDetailRefTripSearchDoor2DoorResponse JourneyDetailRef { get; set; }
        public FreqTripSearchDoor2DoorResponse Freq { get; set; }
        public string JourneyStatus { get; set; }
        public PolylineGroupTripSearchDoor2DoorResponse PolylineGroup { get; set; }
        public StopsTripSearchDoor2DoorResponse Stops { get; set; }
        public JourneyDetailTripSearchDoor2DoorResponse JourneyDetail { get; set; }
        public string number { get; set; }
        public string category { get; set; }
        public bool? reachable { get; set; }
        public string waitingState { get; set; }
        public string direction { get; set; }
        public string directionFlag { get; set; }
        public string minimumChangeDuration { get; set; }
        public MessagesTripSearchDoor2DoorResponse Messages { get; set; }
    }

    public class MessageCategoryTripSearchDoor2DoorResponse
    {
        public int id { get; set; }
    }

    public class MessagesTripSearchDoor2DoorResponse
    {
        public List<MessageTripSearchDoor2DoorResponse> Message { get; set; }
    }

    public class MessageTripSearchDoor2DoorResponse
    {
        public AffectedStopsTripSearchDoor2DoorResponse affectedStops { get; set; }
        public ValidFromStopTripSearchDoor2DoorResponse validFromStop { get; set; }
        public ValidToStopTripSearchDoor2DoorResponse validToStop { get; set; }
        public List<MessageCategoryTripSearchDoor2DoorResponse> messageCategory { get; set; }
        public string id { get; set; }
        public bool act { get; set; }
        public string head { get; set; }
        public string text { get; set; }
        public string category { get; set; }
        public int priority { get; set; }
        public int products { get; set; }
        public string icon { get; set; }
        public int routeIdxFrom { get; set; }
        public int routeIdxTo { get; set; }
    }
    public class AffectedStopsTripSearchDoor2DoorResponse
    {
        public List<StopLocationTripSearchDoor2DoorResponse> StopLocation { get; set; }
    }

    public class ValidFromStopTripSearchDoor2DoorResponse
    {
        public List<string> altId { get; set; }
        public string name { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public int routeIdx { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public string minimumChangeDuration { get; set; }
    }

    public class StopLocationTripSearchDoor2DoorResponse
    {
        public List<string> altId { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public string name { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public int products { get; set; }
    }



    public class ValidToStopTripSearchDoor2DoorResponse
    {
        public List<string> altId { get; set; }
        public string name { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public int routeIdx { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public string minimumChangeDuration { get; set; }
    }

    public class LegListTripSearchDoor2DoorResponse
    {
        public List<LegTripSearchDoor2DoorResponse> Leg { get; set; }
    }

    public class NoteTripSearchDoor2DoorResponse
    {
        public string value { get; set; }
        public string key { get; set; }
        public string type { get; set; }
        public int priority { get; set; }
        public string txtN { get; set; }
    }

    public class NotesTripSearchDoor2DoorResponse
    {
        public List<NoteTripSearchDoor2DoorResponse> Note { get; set; }
    }

    public class OperatorInfoTripSearchDoor2DoorResponse
    {
        public string name { get; set; }
        public string nameS { get; set; }
        public string nameN { get; set; }
        public string nameL { get; set; }
        public string id { get; set; }
        public string url { get; set; }
    }

    public class OriginTripSearchDoor2DoorResponse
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
        public int tz { get; set; }
        public NotesTripSearchDoor2DoorResponse Notes { get; set; }
        public List<string> altId { get; set; }
        public int? routeIdx { get; set; }
        public string minimumChangeDuration { get; set; }
        public string prognosisType { get; set; }
        public List<string> mainMastAltId { get; set; }
        public MainMastTripSearchDoor2DoorResponse mainMast { get; set; }
        public bool? hasMainMast { get; set; }
        public string mainMastId { get; set; }
        public string mainMastExtId { get; set; }
        public double? mainMastLon { get; set; }
        public double? mainMastLat { get; set; }
        public bool? entry { get; set; }
    }

    public class MainMastTripSearchDoor2DoorResponse
    {
        public LocationNotesTripSearchDoor2DoorResponse LocationNotes { get; set; }
        public List<string> altId { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public bool isMainMast { get; set; }
        public string name { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public int products { get; set; }
        public bool meta { get; set; }
    }

    public class PolylineDescTripSearchDoor2DoorResponse
    {
        public List<double> crd { get; set; }
        public bool delta { get; set; }
        public int dim { get; set; }
        public string crdEncS { get; set; }
    }

    public class PolylineGroupTripSearchDoor2DoorResponse
    {
        public List<PolylineDescTripSearchDoor2DoorResponse> polylineDesc { get; set; }
    }

    public class ProductTripSearchDoor2DoorResponse
    {
        public IconTripSearchDoor2DoorResponse icon { get; set; }
        public string name { get; set; }
        public string internalName { get; set; }
        public OperatorInfoTripSearchDoor2DoorResponse operatorInfo { get; set; }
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
        public int? routeIdxFrom { get; set; }
        public int? routeIdxTo { get; set; }
        public string matchId { get; set; }

    }


    public class ResultStatusTripSearchDoor2DoorResponse
    {
        public bool timeDiffCritical { get; set; }
    }


    public class ServiceDayTripSearchDoor2DoorResponse
    {
        public string planningPeriodBegin { get; set; }
        public string planningPeriodEnd { get; set; }
        public string sDaysR { get; set; }
        public string sDaysI { get; set; }
        public string sDaysB { get; set; }
    }

    public class StopTripSearchDoor2DoorResponse
    {
        public NotesTripSearchDoor2DoorResponse Notes { get; set; }
        public List<string> altId { get; set; }
        public string name { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public int routeIdx { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public string depTime { get; set; }
        public string depDate { get; set; }
        public int depTz { get; set; }
        public string depDir { get; set; }
        public string minimumChangeDuration { get; set; }
        public string arrTime { get; set; }
        public string arrDate { get; set; }
        public int? arrTz { get; set; }
        public string arrPrognosisType { get; set; }
        public string depPrognosisType { get; set; }
        public List<string> mainMastAltId { get; set; }
        public MainMastTripSearchDoor2DoorResponse mainMast { get; set; }
        public bool? hasMainMast { get; set; }
        public string mainMastId { get; set; }
        public string mainMastExtId { get; set; }
        public double? mainMastLon { get; set; }
        public double? mainMastLat { get; set; }
        public bool? entry { get; set; }
    }

    public class StopsTripSearchDoor2DoorResponse
    {
        public List<StopTripSearchDoor2DoorResponse> Stop { get; set; }
    }

    public class TechnicalMessageTripSearchDoor2DoorResponse
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesTripSearchDoor2DoorResponse
    {
        public List<TechnicalMessageTripSearchDoor2DoorResponse> TechnicalMessage { get; set; }
    }

    public class TripTripSearchDoor2DoorResponse
    {
        public OriginTripSearchDoor2DoorResponse Origin { get; set; }
        public DestinationTripSearchDoor2DoorResponse Destination { get; set; }
        public List<ServiceDayTripSearchDoor2DoorResponse> ServiceDays { get; set; }
        public FreqTripSearchDoor2DoorResponse Freq { get; set; }
        public LegListTripSearchDoor2DoorResponse LegList { get; set; }
        public string calculation { get; set; }
        public TripStatusTripSearchDoor2DoorResponse TripStatus { get; set; }
        public int idx { get; set; }
        public string tripId { get; set; }
        public string ctxRecon { get; set; }
        public string duration { get; set; }
        public string rtDuration { get; set; }
        public string checksum { get; set; }
        public int transferCount { get; set; }
        public TariffResultTripSearchDoor2DoorResponse TariffResult { get; set; }
    }

    public class TripStatusTripSearchDoor2DoorResponse
    {
        public bool convenient { get; set; }
        public int hintCode { get; set; }
    }

    public class PolylineGroup2TripSearchDoor2DoorResponse
    {
        public List<PolylineDescTripSearchDoor2DoorResponse> polylineDesc { get; set; }
    }


    public class TariffResultTripSearchDoor2DoorResponse
    {
        public List<FareSetItemTripSearchDoor2DoorResponse> fareSetItem { get; set; }
    }


    public class LocationNoteTripSearchDoor2DoorResponse
    {
        public string value { get; set; }
        public string key { get; set; }
        public string type { get; set; }
        public string txtN { get; set; }
    }

    public class LocationNotesTripSearchDoor2DoorResponse
    {
        public List<LocationNoteTripSearchDoor2DoorResponse> LocationNote { get; set; }
    }

}
