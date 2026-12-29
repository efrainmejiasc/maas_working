using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveDepartureBoardResponseDto : CommonPropertyResponseDto
    {
        public RetrieveDepartureBoardResponse data { get; set; }
    }

    public class RetrieveDepartureBoardResponse
    {
        public List<DepartureBoardResponse> departure { get; set; }
        public TechnicalMessagesDepartureBoardResponse technicalMessages { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public DateTime planRtTs { get; set; }
        public string requestId { get; set; }

        public string errorCode { get; set; }
        public string errorText { get; set; }
        public string internalErrorCode { get; set; }
    }

    public class BackgroundColorDepartureBoardResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class DepartureBoardResponse
    {
        public JourneyDetailRefDepartureBoardResponse journeyDetailRef { get; set; }
        public string journeyStatus { get; set; }
        public ProductAtStopDepartureBoardResponse productAtStop { get; set; }
        public List<ProductDepartureBoardResponse> product { get; set; }
        public NotesDepartureBoardResponse notes { get; set; }
        public List<string> altId { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string stop { get; set; }
        public string stopid { get; set; }
        public string stopExtId { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public string time { get; set; }
        public string date { get; set; }
        public bool reachable { get; set; }
        public string direction { get; set; }
        public string directionFlag { get; set; }


        public OriginStopDepartureBoardResponse originStop { get; set; }
        public DestinationStopDepartureBoardResponse destinationStop { get; set; }
        public MessagesDepartureBoardResponse messages { get; set; }
        public string prognosisType { get; set; }
        public int tz { get; set; }
        public string rtTime { get; set; }
        public string rtDate { get; set; }
        public int rtTz { get; set; }
        public List<string> mainMastAltId { get; set; }
        public MainMastDepartureBoardResponse mainMast { get; set; }
        public bool? hasMainMast { get; set; }
        public string mainMastId { get; set; }
        public string mainMastExtId { get; set; }
        public double? mainMastLon { get; set; }
        public double? mainMastLat { get; set; }
        public bool? entry { get; set; }
    }

    public class ForegroundColorDepartureBoardResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class IconDepartureBoardResponse
    {
        public ForegroundColorDepartureBoardResponse foregroundColor { get; set; }
        public BackgroundColorDepartureBoardResponse backgroundColor { get; set; }
        public string res { get; set; }
    }

    public class JourneyDetailRefDepartureBoardResponse
    {
        public string @ref { get; set; }
    }

    public class NoteDepartureBoardResponse
    {
        public string value { get; set; }
        public string key { get; set; }
        public string type { get; set; }
        public int priority { get; set; }
        public string txtN { get; set; }
    }

    public class NotesDepartureBoardResponse
    {
        public List<NoteDepartureBoardResponse> note { get; set; }
    }

    public class OperatorInfoDepartureBoardResponse
    {
        public string name { get; set; }
        public string nameS { get; set; }
        public string nameN { get; set; }
        public string nameL { get; set; }
        public string id { get; set; }
        public string url { get; set; }
    }

    public class ProductDepartureBoardResponse
    {
        public IconDepartureBoardResponse icon { get; set; }
        public OperatorInfoDepartureBoardResponse operatorInfo { get; set; }
        public LineInfoDepartureBoardResponse lineInfo { get; set; }
        public string name { get; set; }
        public string internalName { get; set; }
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
        public int routeIdxFrom { get; set; }
        public int routeIdxTo { get; set; }
        public string matchId { get; set; }
    }


    public class ProductAtStopDepartureBoardResponse
    {
        public IconDepartureBoardResponse icon { get; set; }
        public OperatorInfoDepartureBoardResponse operatorInfo { get; set; }
        public LineInfoDepartureBoardResponse lineInfo { get; set; }
        public string name { get; set; }
        public string internalName { get; set; }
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

    public class TechnicalMessageDepartureBoardResponse
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesDepartureBoardResponse
    {
        public List<TechnicalMessageDepartureBoardResponse> technicalMessage { get; set; }
    }

    //////////////////////////////////////////////////////////////////////////////////////////////////////////////




    public class AffectedStopsDepartureBoardResponse
    {
        public List<StopLocationDepartureBoardResponse> stopLocation { get; set; }
    }

    public class DestinationStopDepartureBoardResponse
    {
        public NotesDepartureBoardResponse notes { get; set; }
        public List<string> altId { get; set; }
        public string name { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public string arrTime { get; set; }
        public string arrDate { get; set; }
        public int arrTz { get; set; }
        public bool alighting { get; set; }
        public bool boarding { get; set; }
        public string minimumChangeDuration { get; set; }
        public List<string> mainMastAltId { get; set; }
        public MainMastDepartureBoardResponse mainMast { get; set; }
        public bool? hasMainMast { get; set; }
        public string mainMastId { get; set; }
        public string mainMastExtId { get; set; }
        public double? mainMastLon { get; set; }
        public double? mainMastLat { get; set; }
        public bool? entry { get; set; }
    }

    public class GlobalIdDepartureBoardResponse
    {
        public string id { get; set; }
        public string type { get; set; }
    }
    public class LineInfoDepartureBoardResponse
    {
        public List<GlobalIdDepartureBoardResponse> globalIds { get; set; }
        public string lineId { get; set; }
    }

    public class LocationNoteDepartureBoardResponse
    {
        public string value { get; set; }
        public string key { get; set; }
        public string type { get; set; }
        public string txtN { get; set; }
    }

    public class LocationNotesDepartureBoardResponse
    {
        public List<LocationNoteDepartureBoardResponse> locationNote { get; set; }
    }

    public class MainMastDepartureBoardResponse
    {
        public LocationNotesDepartureBoardResponse locationNotes { get; set; }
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

    public class MessageDepartureBoardResponse
    {
        public AffectedStopsDepartureBoardResponse affectedStops { get; set; }
        public ValidFromStopDepartureBoardResponse validFromStop { get; set; }
        public ValidToStopDepartureBoardResponse validToStop { get; set; }
        public List<MessageCategoryDepartureBoardResponse> messageCategory { get; set; }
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

    public class MessageCategoryDepartureBoardResponse
    {
        public int id { get; set; }
    }

    public class MessagesDepartureBoardResponse
    {
        public List<MessageDepartureBoardResponse> message { get; set; }
    }

    public class OriginStopDepartureBoardResponse
    {
        public NotesDepartureBoardResponse notes { get; set; }
        public List<string> altId { get; set; }
        public string name { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public string depTime { get; set; }
        public string depDate { get; set; }
        public int depTz { get; set; }
        public bool alighting { get; set; }
        public bool boarding { get; set; }
        public string minimumChangeDuration { get; set; }
        public List<string> mainMastAltId { get; set; }
        public MainMastDepartureBoardResponse mainMast { get; set; }
        public bool? hasMainMast { get; set; }
        public string mainMastId { get; set; }
        public string mainMastExtId { get; set; }
        public double? mainMastLon { get; set; }
        public double? mainMastLat { get; set; }
        public bool? entry { get; set; }
    }





    public class ProductAtStop2DepartureBoardResponse
    {
        public IconDepartureBoardResponse icon { get; set; }
        public OperatorInfoDepartureBoardResponse operatorInfo { get; set; }
        public LineInfoDepartureBoardResponse lineInfo { get; set; }
        public string name { get; set; }
        public string internalName { get; set; }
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
    }



    public class StopLocationDepartureBoardResponse
    {
        public LocationNotesDepartureBoardResponse locationNotes { get; set; }
        public List<ProductAtStopDepartureBoardResponse> productAtStop { get; set; }
        public List<string> altId { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public string name { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public int products { get; set; }
    }

    public class ValidFromStopDepartureBoardResponse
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

    public class ValidToStopDepartureBoardResponse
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

}
