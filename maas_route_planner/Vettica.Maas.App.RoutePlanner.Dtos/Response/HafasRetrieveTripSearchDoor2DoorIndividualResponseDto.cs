using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveTripSearchDoor2DoorIndividualResponseDto : CommonPropertyResponseDto
    {
        public RetrieveTripSearchDoor2DoorIndividualResponse data { get; set; }
    }

    public class RetrieveTripSearchDoor2DoorIndividualResponse
    {
        public List<TripDoor2DoorIndividualResponse> Trip { get; set; }
        public ResultStatusDoor2DoorIndividualResponse ResultStatus { get; set; }
        public TechnicalMessagesDoor2DoorIndividualResponse TechnicalMessages { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public DateTime planRtTs { get; set; }
        public string requestId { get; set; }

        public string errorCode { get; set; }
        public string errorText { get; set; }
        public string internalErrorCode { get; set; }
    }

    public class BackgroundColorDoor2DoorIndividualResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class DestinationDoor2DoorIndividualResponse
    {
        public string name { get; set; }
        public string type { get; set; }
        public string id { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public string time { get; set; }
        public string date { get; set; }
    }

    public class EdgeDoor2DoorIndividualResponse
    {
        public string edgeId { get; set; }
        public string graphId { get; set; }
    }

    public class ForegroundColorDoor2DoorIndividualResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class GisRefDoor2DoorIndividualResponse
    {
        public string @ref { get; set; }
    }

    public class GisRouteDoor2DoorIndividualResponse
    {
        public List<SegDoor2DoorIndividualResponse> seg { get; set; }
        public PolylineGroupDoor2DoorIndividualResponse polylineGroup { get; set; }
        public int dist { get; set; }
        public string durS { get; set; }
        public int dirGeo { get; set; }
        public string edgeHashS { get; set; }
        public string edgeHashR { get; set; }
    }

    public class IconDoor2DoorIndividualResponse
    {
        public ForegroundColorDoor2DoorIndividualResponse foregroundColor { get; set; }
        public BackgroundColorDoor2DoorIndividualResponse backgroundColor { get; set; }
        public string res { get; set; }
    }

    public class LegDoor2DoorIndividualResponse
    {
        public OriginDoor2DoorIndividualResponse Origin { get; set; }
        public DestinationDoor2DoorIndividualResponse Destination { get; set; }
        public GisRefDoor2DoorIndividualResponse GisRef { get; set; }
        public GisRouteDoor2DoorIndividualResponse GisRoute { get; set; }
        public List<ProductDoor2DoorIndividualResponse> Product { get; set; }
        public string id { get; set; }
        public int idx { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string duration { get; set; }
        public int dist { get; set; }
    }

    public class LegListDoor2DoorIndividualResponse
    {
        public List<LegDoor2DoorIndividualResponse> Leg { get; set; }
    }

    public class NoteDoor2DoorIndividualResponse
    {
        public string value { get; set; }
        public string key { get; set; }
        public string type { get; set; }
        public string txtN { get; set; }
    }

    public class NotesDoor2DoorIndividualResponse
    {
        public List<NoteDoor2DoorIndividualResponse> Note { get; set; }
    }

    public class OriginDoor2DoorIndividualResponse
    {
        public string name { get; set; }
        public string type { get; set; }
        public string id { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public string time { get; set; }
        public string date { get; set; }
    }

    public class PolylineDescDoor2DoorIndividualResponse
    {
        public List<double> crd { get; set; }
        public bool delta { get; set; }
        public int dim { get; set; }
        public string crdEncYX { get; set; }
        public string crdEncS { get; set; }
    }

    public class PolylineGroupDoor2DoorIndividualResponse
    {
        public List<PolylineDescDoor2DoorIndividualResponse> polylineDesc { get; set; }
    }

    public class ProductDoor2DoorIndividualResponse
    {
        public IconDoor2DoorIndividualResponse icon { get; set; }
        public string name { get; set; }
        public string internalName { get; set; }
    }

    public class ResultStatusDoor2DoorIndividualResponse
    {
        public bool timeDiffCritical { get; set; }
    }

    public class SegDoor2DoorIndividualResponse
    {
        public NotesDoor2DoorIndividualResponse Notes { get; set; }
        public List<EdgeDoor2DoorIndividualResponse> Edge { get; set; }
        public string name { get; set; }
        public string rType { get; set; }
        public string man { get; set; }
        public string manTx { get; set; }
        public string ori { get; set; }
        public int polyS { get; set; }
        public int polyE { get; set; }
        public int dist { get; set; }
        public string durS { get; set; }
    }

    public class TechnicalMessageDoor2DoorIndividualResponse
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesDoor2DoorIndividualResponse
    {
        public List<TechnicalMessageDoor2DoorIndividualResponse> TechnicalMessage { get; set; }
    }

    public class TripDoor2DoorIndividualResponse
    {
        public OriginDoor2DoorIndividualResponse Origin { get; set; }
        public DestinationDoor2DoorIndividualResponse Destination { get; set; }
        public LegListDoor2DoorIndividualResponse LegList { get; set; }
        public string calculation { get; set; }
        public TripStatusDoor2DoorIndividualResponse TripStatus { get; set; }
        public int idx { get; set; }
        public string tripId { get; set; }
        public string ctxRecon { get; set; }
        public string duration { get; set; }
        public string checksum { get; set; }
    }

    public class TripStatusDoor2DoorIndividualResponse
    {
        public int hintCode { get; set; }
    }
}
