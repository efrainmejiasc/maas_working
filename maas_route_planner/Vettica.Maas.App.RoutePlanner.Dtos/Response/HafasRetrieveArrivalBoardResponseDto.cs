using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveArrivalBoardResponseDto : CommonPropertyResponseDto
    {
        public RetrieveArrivalBoardResponse data { get;set; }
    }
    public class RetrieveArrivalBoardResponse
    {
        public List<ArrivalBoardResponse> arrival { get; set; }
        public TechnicalMessagesArrivalBoardResponse technicalMessages { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public DateTime planRtTs { get; set; }
        public string requestId { get; set; }

        public string errorCode { get; set; }
        public string errorText { get; set; }
        public string internalErrorCode { get; set; }
    }

    public class ArrivalBoardResponse
    {
        public JourneyDetailRefArrivalBoardResponse journeyDetailRef { get; set; }
        public string journeyStatus { get; set; }
        public ProductAtStopArrivalBoardResponse productAtStop { get; set; }
        public List<ProductArrivalBoardResponse> product { get; set; }
        public NotesArrivalBoardResponse notes { get; set; }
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
        public string origin { get; set; }


        public OriginStopArrivalBoardResponse originStop { get; set; }
        public DestinationStopArrivalBoardResponse destinationStop { get; set; }
        public MessagesArrivalBoardResponse messages { get; set; }
        public string prognosisType { get; set; }
        public int tz { get; set; }
        public string rtTime { get; set; }
        public string rtDate { get; set; }
        public int rtTz { get; set; }
    }

    public class MessagesArrivalBoardResponse
    {
        public List<MessageArrivalBoardResponse> message { get; set; }
    }

    public class MessageArrivalBoardResponse
    {
        public AffectedStopsArrivalBoardResponse affectedStops { get; set; }
        public ValidFromStopArrivalBoardResponse validFromStop { get; set; }
        public ValidToStopArrivalBoardResponse validToStop { get; set; }
        public List<MessageCategoryArrivalBoardResponse> messageCategory { get; set; }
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

    public class ValidToStopArrivalBoardResponse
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

    public class ValidFromStopArrivalBoardResponse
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

    public class AffectedStopsArrivalBoardResponse
    {
        public List<StopLocationArrivalBoardResponse> stopLocation { get; set; }
    }

    public class StopLocationArrivalBoardResponse
    {
        public LocationNotesArrivalBoardResponse locationNotes { get; set; }
        public List<ProductAtStopArrivalBoardResponse> productAtStop { get; set; }
        public List<string> altId { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public string name { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public int products { get; set; }
    }

    public class ProductAtStopArrivalBoardResponse
    {
        public IconArrivalBoardResponse icon { get; set; }
        public OperatorInfoArrivalBoardResponse operatorInfo { get; set; }
        public LineInfoArrivalBoardResponse lineInfo { get; set; }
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


    public class LineInfoArrivalBoardResponse
    {
        public List<GlobalIdArrivalBoardResponse> globalIds { get; set; }
        public string lineId { get; set; }
    }

    public class GlobalIdArrivalBoardResponse
    {
        public string id { get; set; }
        public string type { get; set; }
    }


    public class LocationNotesArrivalBoardResponse
    {
        public List<LocationNoteArrivalBoardResponse> locationNote { get; set; }
    }

    public class LocationNoteArrivalBoardResponse
    {
        public string value { get; set; }
        public string key { get; set; }
        public string type { get; set; }
        public string txtN { get; set; }
    }

    public class MessageCategoryArrivalBoardResponse
    {
        public int id { get; set; }
    }

    public class DestinationStopArrivalBoardResponse
    {
        public NotesArrivalBoardResponse notes { get; set; }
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
    }

    public class OriginStopArrivalBoardResponse
    {
        public NotesArrivalBoardResponse notes { get; set; }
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
    }

    public class NotesArrivalBoardResponse
    {
        public List<NoteArrivalBoardResponse> note { get; set; }
    }

    public class NoteArrivalBoardResponse
    {
        public string value { get; set; }
        public string key { get; set; }
        public string type { get; set; }
        public int priority { get; set; }
        public string txtN { get; set; }
    }

    public class BackgroundColorArrivalBoardResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class ForegroundColorArrivalBoardResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class IconArrivalBoardResponse
    {
        public ForegroundColorArrivalBoardResponse foregroundColor { get; set; }
        public BackgroundColorArrivalBoardResponse backgroundColor { get; set; }
        public string res { get; set; }
    }

    public class JourneyDetailRefArrivalBoardResponse
    {
        public string @ref { get; set; }
    }

    public class OperatorInfoArrivalBoardResponse
    {
        public string name { get; set; }
        public string nameS { get; set; }
        public string nameN { get; set; }
        public string nameL { get; set; }
        public string id { get; set; }
    }

    public class ProductArrivalBoardResponse
    {
        public IconArrivalBoardResponse icon { get; set; }
        public OperatorInfoArrivalBoardResponse operatorInfo { get; set; }
        public LineInfoArrivalBoardResponse lineInfo { get; set; }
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

    public class TechnicalMessageArrivalBoardResponse
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesArrivalBoardResponse
    {
        public List<TechnicalMessageArrivalBoardResponse> technicalMessage { get; set; }
    }

    public class ProductAtStop2ArrivalBoardResponse
    {
        public IconArrivalBoardResponse icon { get; set; }
        public OperatorInfoArrivalBoardResponse operatorInfo { get; set; }
        public LineInfoArrivalBoardResponse lineInfo { get; set; }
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

}
