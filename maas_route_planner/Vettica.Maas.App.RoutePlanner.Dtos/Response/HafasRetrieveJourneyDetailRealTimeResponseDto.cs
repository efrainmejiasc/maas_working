using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;
using static System.Formats.Asn1.AsnWriter;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveJourneyDetailRealTimeResponseDto : CommonPropertyResponseDto
    {
        public  RetrieveJourneyDetailRealTimeResponse data { get;set; }
    }

    public class RetrieveJourneyDetailRealTimeResponse
    {
        public StopsJourneyDetailRealTimeResponse Stops { get; set; }
        public NamesJourneyDetailRealTimeResponse Names { get; set; }
        public List<ProductJourneyDetailRealTimeResponse> Product { get; set; }
        public DirectionsJourneyDetailRealTimeResponse Directions { get; set; }
        public MessagesJourneyDetailRealTimeResponse Messages { get; set; }
        public string JourneyStatus { get; set; }
        public PolylineGroupJourneyDetailRealTimeResponse PolylineGroup { get; set; }
        public List<ServiceDayJourneyDetailRealTimeResponse> ServiceDays { get; set; }
        public TechnicalMessagesJourneyDetailRealTimeResponse TechnicalMessages { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public DateTime? planRtTs { get; set; }
        public string requestId { get; set; }
        public bool reachable { get; set; }
        public string dayOfOperation { get; set; }
        public string @ref { get; set; }
    }

    public class AffectedStopsJourneyDetailRealTimeResponse
    {
        public List<StopLocationJourneyDetailRealTimeResponse> StopLocation { get; set; }
    }

    public class BackgroundColorJourneyDetailRealTimeResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class DirectionJourneyDetailRealTimeResponse
    {
        public string value { get; set; }
        public string flag { get; set; }
        public int routeIdxFrom { get; set; }
        public int routeIdxTo { get; set; }
    }

    public class DirectionsJourneyDetailRealTimeResponse
    {
        public List<DirectionJourneyDetailRealTimeResponse> Direction { get; set; }
    }

    public class ForegroundColorJourneyDetailRealTimeResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class IconJourneyDetailRealTimeResponse
    {
        public ForegroundColorJourneyDetailRealTimeResponse foregroundColor { get; set; }
        public BackgroundColorJourneyDetailRealTimeResponse backgroundColor { get; set; }
        public string res { get; set; }
    }

    public class MessageJourneyDetailRealTimeResponse
    {
        public AffectedStopsJourneyDetailRealTimeResponse affectedStops { get; set; }
        public ValidFromStopJourneyDetailRealTimeResponse validFromStop { get; set; }
        public ValidToStopJourneyDetailRealTimeResponse validToStop { get; set; }
        public List<MessageCategoryJourneyDetailRealTimeResponse> messageCategory { get; set; }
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

    public class MessageCategoryJourneyDetailRealTimeResponse
    {
        public int id { get; set; }
    }

    public class MessagesJourneyDetailRealTimeResponse
    {
        public List<MessageJourneyDetailRealTimeResponse> Message { get; set; }
    }

    public class NameJourneyDetailRealTimeResponse
    {
        public ProductJourneyDetailRealTimeResponse Product { get; set; }
        public string name { get; set; }
        public string number { get; set; }
        public string category { get; set; }
        public int routeIdxFrom { get; set; }
        public int routeIdxTo { get; set; }
    }

    public class NamesJourneyDetailRealTimeResponse
    {
        public List<NameJourneyDetailRealTimeResponse> Name { get; set; }
    }

    public class OperatorInfoJourneyDetailRealTimeResponse
    {
        public string name { get; set; }
        public string nameS { get; set; }
        public string nameN { get; set; }
        public string nameL { get; set; }
        public string id { get; set; }
    }

    public class PolylineDescJourneyDetailRealTimeResponse
    {
        public List<double> crd { get; set; }
        public bool delta { get; set; }
        public int dim { get; set; }
        public string crdEncS { get; set; }
    }

    public class PolylineGroupJourneyDetailRealTimeResponse
    {
        public List<PolylineDescJourneyDetailRealTimeResponse> polylineDesc { get; set; }
    }

    public class ProductJourneyDetailRealTimeResponse
    {
        public IconJourneyDetailRealTimeResponse icon { get; set; }
        public OperatorInfoJourneyDetailRealTimeResponse operatorInfo { get; set; }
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



    public class ServiceDayJourneyDetailRealTimeResponse
    {
        public string planningPeriodBegin { get; set; }
        public string planningPeriodEnd { get; set; }
        public string sDaysR { get; set; }
        public string sDaysI { get; set; }
        public string sDaysB { get; set; }
        public int routeIdxFrom { get; set; }
        public int routeIdxTo { get; set; }
    }

    public class StopJourneyDetailRealTimeResponse
    {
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
        public string minimumChangeDuration { get; set; }
        public string arrTime { get; set; }
        public string arrDate { get; set; }
    }

    public class StopLocationJourneyDetailRealTimeResponse
    {
        public List<string> altId { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public string name { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public int products { get; set; }
    }

    public class StopsJourneyDetailRealTimeResponse
    {
        public List<StopJourneyDetailRealTimeResponse> Stop { get; set; }
    }

    public class TechnicalMessageJourneyDetailRealTimeResponse
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesJourneyDetailRealTimeResponse
    {
        public List<TechnicalMessageJourneyDetailRealTimeResponse> TechnicalMessage { get; set; }
    }

    public class ValidFromStopJourneyDetailRealTimeResponse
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

    public class ValidToStopJourneyDetailRealTimeResponse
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
