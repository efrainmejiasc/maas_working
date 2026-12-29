using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;
using static System.Formats.Asn1.AsnWriter;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveJourneyDetailObjectResponseDto 
    {
        public StopsJourneyDetailObjectResponse stops { get; set; }
        public NamesJourneyDetailObjectResponse names { get; set; }
        public List<ProductJourneyDetailObjectResponse> product { get; set; }
        public DirectionsJourneyDetailObjectResponse directions { get; set; }
        public MessagesJourneyDetailObjectResponse messages { get; set; }
        public string journeyStatus { get; set; }
        public PolylineGroupJourneyDetailObjectResponse polylineGroup { get; set; }
        public List<ServiceDayJourneyDetailObjectResponse> serviceDays { get; set; }
        public TechnicalMessagesJourneyDetailObjectResponse technicalMessages { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public DateTime planRtTs { get; set; }
        public string requestId { get; set; }
        public string @ref { get; set; }
        public bool reachable { get; set; }
        public string dayOfOperation { get; set; }
        public LastPos lastPos { get; set; }
    }

    public class LastPos
    {
        public double lon { get; set; }
        public double lat { get; set; }
    }
    public class AffectedStopsJourneyDetailObjectResponse
    {
        public List<StopLocationJourneyDetailObjectResponse> stopLocation { get; set; }
    }

    public class BackgroundColorJourneyDetailObjectResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class DirectionJourneyDetailObjectResponse
    {
        public string value { get; set; }
        public string flag { get; set; }
        public int routeIdxFrom { get; set; }
        public int routeIdxTo { get; set; }
    }

    public class DirectionsJourneyDetailObjectResponse
    {
        public List<DirectionJourneyDetailObjectResponse> direction { get; set; }
    }

    public class ForegroundColorJourneyDetailObjectResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class GlobalIdJourneyDetailObjectResponse
    {
        public string id { get; set; }
        public string type { get; set; }
    }

    public class IconJourneyDetailObjectResponse
    {
        public ForegroundColorJourneyDetailObjectResponse foregroundColor { get; set; }
        public BackgroundColorJourneyDetailObjectResponse backgroundColor { get; set; }
        public string res { get; set; }
    }

    public class LineInfoJourneyDetailObjectResponse
    {
        public List<GlobalIdJourneyDetailObjectResponse> globalIds { get; set; }
        public string lineId { get; set; }
    }

    public class LocationNoteJourneyDetailObjectResponse
    {
        public string value { get; set; }
        public string key { get; set; }
        public string type { get; set; }
        public string txtN { get; set; }
    }

    public class LocationNotesJourneyDetailObjectResponse
    {
        public List<LocationNoteJourneyDetailObjectResponse> locationNote { get; set; }
    }

    public class MessageJourneyDetailObjectResponse
    {
        public AffectedStopsJourneyDetailObjectResponse affectedStops { get; set; }
        public ValidFromStopJourneyDetailObjectResponse validFromStop { get; set; }
        public ValidToStopJourneyDetailObjectResponse validToStop { get; set; }
        public List<MessageCategoryJourneyDetailObjectResponse> messageCategory { get; set; }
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

    public class MessageCategoryJourneyDetailObjectResponse
    {
        public int id { get; set; }
    }

    public class MessagesJourneyDetailObjectResponse
    {
        public List<MessageJourneyDetailObjectResponse> message { get; set; }
    }

    public class NameJourneyDetailObjectResponse
    {
        public ProductJourneyDetailObjectResponse product { get; set; }
        public string name { get; set; }
        public string number { get; set; }
        public string category { get; set; }
        public int routeIdxFrom { get; set; }
        public int routeIdxTo { get; set; }
    }

    public class NamesJourneyDetailObjectResponse
    {
        public List<NameJourneyDetailObjectResponse> name { get; set; }
    }

    public class NoteJourneyDetailObjectResponse
    {
        public string value { get; set; }
        public string key { get; set; }
        public string type { get; set; }
        public int priority { get; set; }
        public string txtN { get; set; }
    }

    public class NotesJourneyDetailObjectResponse
    {
        public List<NoteJourneyDetailObjectResponse> note { get; set; }
    }

    public class OperatorInfoJourneyDetailObjectResponse
    {
        public string name { get; set; }
        public string nameS { get; set; }
        public string nameN { get; set; }
        public string nameL { get; set; }
        public string id { get; set; }
        public string url { get; set; }
    }

    public class PolylineDescJourneyDetailObjectResponse
    {
        public List<double> crd { get; set; }
        public bool delta { get; set; }
        public int dim { get; set; }
        public string crdEncS { get; set; }
    }

    public class PolylineGroupJourneyDetailObjectResponse
    {
        public List<PolylineDescJourneyDetailObjectResponse> polylineDesc { get; set; }
    }

    public class ProductJourneyDetailObjectResponse
    {
        public IconJourneyDetailObjectResponse icon { get; set; }
        public OperatorInfoJourneyDetailObjectResponse operatorInfo { get; set; }
        public LineInfoJourneyDetailObjectResponse lineInfo { get; set; }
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
        public int routeIdxFrom { get; set; }
        public int routeIdxTo { get; set; }
    }

    public class ServiceDayJourneyDetailObjectResponse
    {
        public string planningPeriodBegin { get; set; }
        public string planningPeriodEnd { get; set; }
        public string sDaysR { get; set; }
        public string sDaysI { get; set; }
        public string sDaysB { get; set; }
        public int routeIdxFrom { get; set; }
        public int routeIdxTo { get; set; }
    }

    public class StopJourneyDetailObjectResponse
    {
        public NotesJourneyDetailObjectResponse notes { get; set; }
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
        public int depTz { get; set; }
        public string depDir { get; set; }
        public bool entry { get; set; }
        public string minimumChangeDuration { get; set; }
        public string arrTime { get; set; }
        public string arrDate { get; set; }
        public int? arrTz { get; set; }
        public string arrPrognosisType { get; set; }
    }

    public class StopLocationJourneyDetailObjectResponse
    {
        public LocationNotesJourneyDetailObjectResponse locationNotes { get; set; }
        public List<string> altId { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public string name { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public int products { get; set; }
        public bool entry { get; set; }
    }

    public class StopsJourneyDetailObjectResponse
    {
        public List<StopJourneyDetailObjectResponse> stop { get; set; }
    }

    public class TechnicalMessageJourneyDetailObjectResponse
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesJourneyDetailObjectResponse
    {
        public List<TechnicalMessageJourneyDetailObjectResponse> technicalMessage { get; set; }
    }

    public class ValidFromStopJourneyDetailObjectResponse
    {
        public List<string> altId { get; set; }
        public string name { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public int routeIdx { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public bool entry { get; set; }
        public string minimumChangeDuration { get; set; }
    }

    public class ValidToStopJourneyDetailObjectResponse
    {
        public List<string> altId { get; set; }
        public string name { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public int routeIdx { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public bool entry { get; set; }
        public string minimumChangeDuration { get; set; }
    }

}
