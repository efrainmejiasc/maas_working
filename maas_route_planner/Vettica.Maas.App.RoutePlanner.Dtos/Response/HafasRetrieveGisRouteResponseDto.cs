using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml.Xsl;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveGisRouteResponseDto : CommonPropertyResponseDto
    {
        public RetrieveGisRouteResponse data { get; set; }
    }

    public class RetrieveGisRouteResponse
    {
        public List<TripGisRouteResponse> Trip { get; set; }
        public TechnicalMessagesGisRouteResponse TechnicalMessages { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public string requestId { get; set; }
    }

    public class BackgroundColorGisRouteResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class DestinationGisRouteResponse
    {
        public List<string> altId { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public string time { get; set; }
        public string date { get; set; }
        public string minimumChangeDuration { get; set; }
    }

    public class ForegroundColorGisRouteResponse
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class GisRefGisRouteResponse
    {
        [JsonPropertyName("ref")]
        public string  Ref { get; set; }
    }

    public class GisRouteGisRouteResponse
    {
        public List<SegGisRouteResponse> seg { get; set; }
        public PolylineGroupGisRouteResponse polylineGroup { get; set; }
        public int dist { get; set; }
        public string durS { get; set; }
        public int dirGeo { get; set; }
        public string edgeHashS { get; set; }
        public string edgeHashR { get; set; }
    }

    public class PolylineDescGisRouteResponse
    {
        public List<double> crd { get; set; }
        public bool delta { get; set; }
        public int dim { get; set; }
        public string crdEncS { get; set; }
    }

    public class PolylineGroupGisRouteResponse
    {
        public List<PolylineDescGisRouteResponse> polylineDesc { get; set; }
    }

    public class IconGisRouteResponse
    {
        public ForegroundColorGisRouteResponse foregroundColor { get; set; }
        public BackgroundColorGisRouteResponse backgroundColor { get; set; }
        public string res { get; set; }
    }

    public class LegGisRouteResponse
    {
        public OriginGisRouteResponse Origin { get; set; }
        public DestinationGisRouteResponse Destination { get; set; }
        public GisRefGisRouteResponse GisRef { get; set; }
        public GisRouteGisRouteResponse GisRoute { get; set; }
        public List<ProductGisRouteResponse> Product { get; set; }
        public string id { get; set; }
        public int idx { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string duration { get; set; }
        public int dist { get; set; }
    }

    public class LegListGisRouteResponse
    {
        public List<LegGisRouteResponse> Leg { get; set; }
    }

    public class OriginGisRouteResponse
    {
        public List<string> altId { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public string time { get; set; }
        public string date { get; set; }
        public string minimumChangeDuration { get; set; }
    }

    public class ProductGisRouteResponse
    {
        public IconGisRouteResponse icon { get; set; }
        public string name { get; set; }
        public string internalName { get; set; }
    }


    public class TechnicalMessageGisRouteResponse
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesGisRouteResponse
    {
        public List<TechnicalMessageGisRouteResponse> TechnicalMessage { get; set; }
    }

    public class TripGisRouteResponse
    {
        public OriginGisRouteResponse Origin { get; set; }
        public DestinationGisRouteResponse Destination { get; set; }
        public LegListGisRouteResponse LegList { get; set; }
        public string calculation { get; set; }
        public TripStatusGisRouteResponse TripStatus { get; set; }
        public string tripId { get; set; }
        public string ctxRecon { get; set; }
        public string duration { get; set; }
        public string rtDuration { get; set; }
        public string checksum { get; set; }
    }

    public class TripStatusGisRouteResponse
    {
        public int hintCode { get; set; }
    }

    public class SegGisRouteResponse
    {
        public NotesGisRouteResponse Notes { get; set; }
        public List<EdgeGisRouteResponse> Edge { get; set; }
        public string rType { get; set; }
        public string man { get; set; }
        public string manTx { get; set; }
        public string ori { get; set; }
        public int polyS { get; set; }
        public int polyE { get; set; }
        public int dist { get; set; }
        public string durS { get; set; }
        public string name { get; set; }
    }

    public class NoteGisRouteResponse
    {
        public string value { get; set; }
        public string key { get; set; }
        public string type { get; set; }
        public string txtN { get; set; }
    }

    public class NotesGisRouteResponse
    {
        public List<NoteGisRouteResponse> Note { get; set; }
    }

    public class EdgeGisRouteResponse
    {
        public string edgeId { get; set; }
        public string graphId { get; set; }
    }

}


