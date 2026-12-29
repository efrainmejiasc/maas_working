using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;


namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveJourneyDetailStringResponseDto 
    {
        public TechnicalMessagesJourneyDetailResponse technicalMessages { get; set; }
        public WarningsJourneyDetailResponse warnings { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public string version { get; set; }
        public DateTime planRtTs { get; set; }
        public string errorCode { get; set; }
        public string errorText { get; set; }
        public string internalErrorCode { get; set; }
        public string internalErrorText { get; set; }
        public string internalErrorTextOut { get; set; }
        public string requestId { get; set; }
        public StopsJourneyDetailResponse stops { get; set; }
        public NamesJourneyDetailResponse names { get; set; }
        public List<ProductJourneyDetailResponse> product { get; set; }
        public DirectionsJourneyDetailResponse directions { get; set; }
        public NotesJourneyDetailResponse notes { get; set; }
        public MessagesJourneyDetailResponse messages { get; set; }
        public string journeyStatus { get; set; }
        public PolylineJourneyDetailResponse polyline { get; set; }
        public PolylineGroupJourneyDetailResponse polylineGroup { get; set; }
        public List<ServiceDayJourneyDetailResponse> serviceDays { get; set; }
        public List<ReferencedJourneyJourneyDetailResponse> referencedJourney { get; set; }
        public LastPosJourneyDetailResponse lastPos { get; set; }
        public DateTime lastPosReported { get; set; }
        public double lastPassRouteIdx { get; set; }
        public double lastPassStopRef { get; set; }
        public double rtLastPassRouteIdx { get; set; }
        public double rtLastPassStopRef { get; set; }
        public List<ParallelJourneyRefJourneyDetailResponse> parallelJourneyRef { get; set; }
        public bool cancelled { get; set; }
        public bool partCancelled { get; set; }
        public bool reachable { get; set; }
        public bool redirected { get; set; }
        public bool uncertainDelay { get; set; }
        public string dayOfOperation { get; set; }
        public string parallelJourneyLinkType { get; set; }
        public string @ref { get; set; }
    }

    public class AffectedJourneyJourneyDetailResponse
    {
        public string journeyOrigin { get; set; }
        public string journeyDestination { get; set; }
        public StopsJourneyDetailResponse stops { get; set; }
        public JourneyDetailRefJourneyDetailResponse journeyDetailRef { get; set; }
        public ProductJourneyDetailResponse product { get; set; }
        public NotesJourneyDetailResponse notes { get; set; }
        public string messages { get; set; }
        public List<OccupancyJourneyDetailResponse> occupancy { get; set; }
        public List<ReferencedJourneyJourneyDetailResponse> referencedJourney { get; set; }
        public JourneyPathJourneyDetailResponse journeyPath { get; set; }
        public List<ParallelJourneyRefJourneyDetailResponse> parallelJourneyRef { get; set; }
        public string name { get; set; }
        public string addName { get; set; }
        public string direction { get; set; }
        public string directionFlag { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public double alt { get; set; }
        public string trainNumber { get; set; }
        public string trainCategory { get; set; }
        public string parallelJourneyLinkType { get; set; }
    }

    public class AffectedProductJourneyDetailResponse
    {
        public IconJourneyDetailResponse icon { get; set; }
        public StatusJourneyDetailResponse status { get; set; }
        public string fromLocation { get; set; }
        public string toLocation { get; set; }
        public OperatorInfoJourneyDetailResponse operatorInfo { get; set; }
        public string name { get; set; }
        public string internalName { get; set; }
        public string addName { get; set; }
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
        public double routeIdxFrom { get; set; }
        public double routeIdxTo { get; set; }
        public string matchId { get; set; }
        public string tarGr { get; set; }
        public string surcharge { get; set; }
        public string outCtrl { get; set; }
        public string locTraffic { get; set; }
        public string shipTraffic { get; set; }
    }

    public class AffectedStopsJourneyDetailResponse
    {
        public List<string> stopLocation { get; set; }
    }

    public class BackgroundColorJourneyDetailResponse
    {
        public double r { get; set; }
        public double g { get; set; }
        public double b { get; set; }
        public double a { get; set; }
        public string hex { get; set; }
    }

    public class BorderColorJourneyDetailResponse
    {
        public double r { get; set; }
        public double g { get; set; }
        public double b { get; set; }
        public double a { get; set; }
        public string hex { get; set; }
    }

    public class ChannelJourneyDetailResponse
    {
        public string name { get; set; }
        public List<UrlJourneyDetailResponse> url { get; set; }
        public string validFromTime { get; set; }
        public string validFromDate { get; set; }
        public string validToTime { get; set; }
        public string validToDate { get; set; }
    }

    public class DirectionJourneyDetailResponse
    {
        public string value { get; set; }
        public string flag { get; set; }
        public double routeIdxFrom { get; set; }
        public double routeIdxTo { get; set; }
    }

    public class DirectionsJourneyDetailResponse
    {
        public List<DirectionJourneyDetailResponse> direction { get; set; }
    }

    public class EdgeJourneyDetailResponse
    {
        [JsonPropertyName("sstop")]
        public string sstop { get; set; }

        [JsonPropertyName("estop")]
        public string estop { get; set; }

        [JsonPropertyName("sStop")]
        public string sStop { get; set; }

        [JsonPropertyName("eStop")]
        public string eStop { get; set; }
        public List<PolylineJourneyDetailResponse> polyline { get; set; }
        public PolylineGroupJourneyDetailResponse polylineGroup { get; set; }
        public IconCoordinateJourneyDetailResponse iconCoordinate { get; set; }
        public List<double> messageRef { get; set; }
        public double direction { get; set; }
    }

    public class EventJourneyDetailResponse
    {
        [JsonPropertyName("sstop")]
        public string sstop { get; set; }

        [JsonPropertyName("estop")]
        public string estop { get; set; }

        [JsonPropertyName("sStop")]
        public string sStop { get; set; }

        [JsonPropertyName("eStop")]
        public string eStop { get; set; }
        public List<string> sectionNum { get; set; }
        public string sTime { get; set; }
        public string sDate { get; set; }
        public string eTime { get; set; }
        public string eDate { get; set; }
        public bool current { get; set; }
    }

    public class ExtInfoJourneyDetailResponse
    {
        public string extId { get; set; }
        public string extIdSrc { get; set; }
    }

    public class ForegroundColorJourneyDetailResponse
    {
        public double r { get; set; }
        public double g { get; set; }
        public double b { get; set; }
        public double a { get; set; }
        public string hex { get; set; }
    }

    public class IconJourneyDetailResponse
    {
        public ForegroundColorJourneyDetailResponse foregroundColor { get; set; }
        public BackgroundColorJourneyDetailResponse backgroundColor { get; set; }
        public BorderColorJourneyDetailResponse borderColor { get; set; }
        public string res { get; set; }
        public string txt { get; set; }
        public string txtS { get; set; }
        public string style { get; set; }
        public string shape { get; set; }
        public string shapeRes { get; set; }
    }

    public class IconCoordinateJourneyDetailResponse
    {
        public double lon { get; set; }
        public double lat { get; set; }
        public double alt { get; set; }
    }

    public class JourneyDetailRefJourneyDetailResponse
    {
        public string @ref { get; set; }
    }

    public class JourneyPathJourneyDetailResponse
    {
        public List<JourneyPathItemJourneyDetailResponse> journeyPathItem { get; set; }
        public List<string> location { get; set; }
        public PolylineGroupJourneyDetailResponse polylineGroup { get; set; }
    }

    public class JourneyPathItemJourneyDetailResponse
    {
        public double progressInTime { get; set; }
        public double progressInPercent { get; set; }
        public double progressAbs { get; set; }
        public string fromLocationId { get; set; }
        public string toLocationId { get; set; }
        public double dirGeo { get; set; }
        public string state { get; set; }
    }

    public class LastPosJourneyDetailResponse
    {
        public double lon { get; set; }
        public double lat { get; set; }
        public double alt { get; set; }
    }

    public class MessageJourneyDetailResponse
    {
        public string dailyDuration { get; set; }
        public List<AffectedProductJourneyDetailResponse> affectedProduct { get; set; }
        public List<AffectedJourneyJourneyDetailResponse> affectedJourney { get; set; }
        public List<EdgeJourneyDetailResponse> edge { get; set; }
        public List<RegionJourneyDetailResponse> region { get; set; }
        public List<EventJourneyDetailResponse> @event { get; set; }
        public AffectedStopsJourneyDetailResponse affectedStops { get; set; }
        public string validFromStop { get; set; }
        public string validToStop { get; set; }
        public TagsJourneyDetailResponse tags { get; set; }
        public List<ChannelJourneyDetailResponse> channel { get; set; }
        public List<MessageCategoryJourneyDetailResponse> messageCategory { get; set; }
        public List<MessageTextJourneyDetailResponse> messageText { get; set; }
        public ValidityDaysJourneyDetailResponse validityDays { get; set; }
        public ExtInfoJourneyDetailResponse extInfo { get; set; }
        public List<NoteJourneyDetailResponse> Note { get; set; }
        public List<string> message { get; set; }
        public string id { get; set; }
        public string externalId { get; set; }
        public bool act { get; set; }
        public string head { get; set; }
        public string lead { get; set; }
        public string text { get; set; }
        public string textInternal { get; set; }
        public string customText { get; set; }
        public string tckr { get; set; }
        public string company { get; set; }
        public string category { get; set; }
        public double priority { get; set; }
        public double products { get; set; }
        public string icon { get; set; }
        public double routeIdxFrom { get; set; }
        public double routeIdxTo { get; set; }
        public string sTime { get; set; }
        public string sDate { get; set; }
        public string eTime { get; set; }
        public string eDate { get; set; }
        public string altStart { get; set; }
        public string altEnd { get; set; }
        public string modTime { get; set; }
        public string modDate { get; set; }
        public string dailyStartingAt { get; set; }
        public string baseType { get; set; }
        public string altSection { get; set; }
    }

    public class MessageCategoryJourneyDetailResponse
    {
        public double id { get; set; }
        public string name { get; set; }
    }

    public class MessagesJourneyDetailResponse
    {
        public List<MessageJourneyDetailResponse> message { get; set; }
    }

    public class MessageTextJourneyDetailResponse
    {
        public List<string> tag { get; set; }
        public List<string> text { get; set; }
    }

    public class NameJourneyDetailResponse
    {
        public ProductJourneyDetailResponse product { get; set; }
        public string name { get; set; }
        public string addName { get; set; }
        public string number { get; set; }
        public string category { get; set; }
        public double routeIdxFrom { get; set; }
        public double routeIdxTo { get; set; }
    }

    public class NamesJourneyDetailResponse
    {
        public List<NameJourneyDetailResponse> name { get; set; }
    }

    public class NoteJourneyDetailResponse
    {
        public string value { get; set; }
        public string key { get; set; }
        public string type { get; set; }
        public double priority { get; set; }
        public string url { get; set; }
        public double routeIdxFrom { get; set; }
        public double routeIdxTo { get; set; }
        public string txtN { get; set; }
        public string txtL { get; set; }
        public string txtS { get; set; }
        public bool rtActivated { get; set; }
        public bool rtDeactivated { get; set; }
    }

    public class NotesJourneyDetailResponse
    {
        public List<NoteJourneyDetailResponse> note { get; set; }
    }

    public class OccupancyJourneyDetailResponse
    {
        public string name { get; set; }
        public double v { get; set; }
        public string number { get; set; }
        public double raw { get; set; }
    }

    public class OperatorInfoJourneyDetailResponse
    {
        public List<string> administration { get; set; }
        public string name { get; set; }
        public string nameS { get; set; }
        public string nameN { get; set; }
        public string nameL { get; set; }
        public string addName { get; set; }
        public string id { get; set; }
    }

    public class ParallelJourneyRefJourneyDetailResponse
    {
        public string fromLocation { get; set; }
        public string toLocation { get; set; }
        public string journeyDetailRef { get; set; }
        public string type { get; set; }
        public string linkType { get; set; }
    }

    public class PolylineJourneyDetailResponse
    {
        public List<double> crd { get; set; }
        public string name { get; set; }
        public bool delta { get; set; }
        public double dim { get; set; }
        public string type { get; set; }
        public string crdEncYX { get; set; }
        public string crdEncZ { get; set; }
        public string crdEncS { get; set; }
    }

    public class Polyline3JourneyDetailResponse
    {
        public List<double> crd { get; set; }
        public string name { get; set; }
        public bool delta { get; set; }
        public double dim { get; set; }
        public string type { get; set; }
        public string crdEncYX { get; set; }
        public string crdEncZ { get; set; }
        public string crdEncS { get; set; }
    }

    public class PolylineDescJourneyDetailResponse
    {
        public List<double> crd { get; set; }
        public string name { get; set; }
        public bool delta { get; set; }
        public double dim { get; set; }
        public string crdEncYX { get; set; }
        public string crdEncZ { get; set; }
        public string crdEncS { get; set; }
    }

    public class PolylineGroupJourneyDetailResponse
    {
        public List<PolylineDescJourneyDetailResponse> polylineDesc { get; set; }
        public string name { get; set; }
        public string coordType { get; set; }
        public string layerName { get; set; }
    }

    public class PolylineGroup2JourneyDetailResponse
    {
        public List<PolylineDescJourneyDetailResponse> polylineDesc { get; set; }
        public string name { get; set; }
        public string coordType { get; set; }
        public string layerName { get; set; }
    }

    public class ProductJourneyDetailResponse
    {
        public IconJourneyDetailResponse icon { get; set; }
        public StatusJourneyDetailResponse status { get; set; }
        public string fromLocation { get; set; }
        public string toLocation { get; set; }
        public OperatorInfoJourneyDetailResponse operatorInfo { get; set; }
        public string name { get; set; }
        public string internalName { get; set; }
        public string addName { get; set; }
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
        public double routeIdxFrom { get; set; }
        public double routeIdxTo { get; set; }
        public string matchId { get; set; }
        public string tarGr { get; set; }
        public string surcharge { get; set; }
        public string outCtrl { get; set; }
        public string locTraffic { get; set; }
        public string shipTraffic { get; set; }
    }

    public class ReferencedJourneyJourneyDetailResponse
    {
        public string journey { get; set; }
        public string type { get; set; }
        public double origFromIdx { get; set; }
        public double origToIdx { get; set; }
        public double refFromIdx { get; set; }
        public double refToIdx { get; set; }
    }

    public class RegionJourneyDetailResponse
    {
        public string name { get; set; }
        public string id { get; set; }
        public List<PolylineJourneyDetailResponse> polyline { get; set; }
        public PolylineGroupJourneyDetailResponse polylineGroup { get; set; }
        public IconCoordinateJourneyDetailResponse iconCoordinate { get; set; }
        public RingJourneyDetailResponse ring { get; set; }
        public List<double> messageRef { get; set; }
    }

    public class RingJourneyDetailResponse
    {
        public double lon { get; set; }
        public double lat { get; set; }
        public double minRadius { get; set; }
        public double maxRadius { get; set; }
    }



    public class RtIconJourneyDetailResponse
    {
        public ForegroundColorJourneyDetailResponse foregroundColor { get; set; }
        public BackgroundColorJourneyDetailResponse backgroundColor { get; set; }
        public BorderColorJourneyDetailResponse borderColor { get; set; }
        public string res { get; set; }
        public string txt { get; set; }
        public string txtS { get; set; }
        public string style { get; set; }
        public string shape { get; set; }
        public string shapeRes { get; set; }
    }

    public class ServiceDayJourneyDetailResponse
    {
        public string planningPeriodBegin { get; set; }
        public string planningPeriodEnd { get; set; }
        public string sDaysR { get; set; }
        public string sDaysI { get; set; }
        public string sDaysB { get; set; }
        public double routeIdxFrom { get; set; }
        public double routeIdxTo { get; set; }
    }

    public class StatusJourneyDetailResponse
    {
        public IconJourneyDetailResponse icon { get; set; }
        public RtIconJourneyDetailResponse rtIcon { get; set; }
        public double code { get; set; }
        public string txt { get; set; }
    }



    public class StopsJourneyDetailResponse
    {
        public List<StopJourneyDetailResponse> stop { get; set; }
    }

    public class StopJourneyDetailResponse
    {
        public NotesJourneyDetailResponse notes { get; set; }
        public List<string> altId { get; set; }
        public string name { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public int routeIdx { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public string depPrognosisType { get; set; }
        public string depTime { get; set; }
        public string depDate { get; set; }
        public string depDir { get; set; }
        public string arrPrognosisType { get; set; }
        public string arrTime { get; set; }
        public string arrDate { get; set; }
        public string minimumChangeDuration { get; set; }
    }



    public class NoteDetailResponseJourneyDetailResponse
    {
        public string value { get; set; }
        public string key { get; set; }
        public string type { get; set; }
        public int priority { get; set; }
        public string txtN { get; set; }
    }


    public class TagsJourneyDetailResponse
    {
        public List<string> tag { get; set; }
    }

    public class TechnicalMessageJourneyDetailResponse
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesJourneyDetailResponse
    {
        public List<TechnicalMessageJourneyDetailResponse> technicalMessage { get; set; }
    }

    public class UrlJourneyDetailResponse
    {
        public string name { get; set; }
        public string url { get; set; }
    }

    public class ValidityDaysJourneyDetailResponse
    {
        public string planningPeriodBegin { get; set; }
        public string planningPeriodEnd { get; set; }
        public string sDaysR { get; set; }
        public string sDaysI { get; set; }
        public string sDaysB { get; set; }
        public double routeIdxFrom { get; set; }
        public double routeIdxTo { get; set; }
    }

    public class WarningJourneyDetailResponse
    {
        public string key { get; set; }
        public string message { get; set; }
    }

    public class WarningsJourneyDetailResponse
    {
        public List<WarningJourneyDetailResponse> warning { get; set; }
    }


}
