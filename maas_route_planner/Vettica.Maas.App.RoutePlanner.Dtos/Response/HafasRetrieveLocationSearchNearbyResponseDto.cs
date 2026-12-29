using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveLocationSearchNearbyResponseDto : CommonPropertyResponseDto
    {
        public RetrieveLocationSearchNearby data {  get; set; }
    }

    public class RetrieveLocationSearchNearby
    {
        public List<StopLocationOrCoordLocationSearchNearby> stopLocationOrCoordLocation { get; set; }
        public TechnicalMessagesSearchNearby TechnicalMessages { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public string requestId { get; set; }
        public string errorCode { get; set; }
        public string errorText { get; set; }
        public string internalErrorCode { get; set; }
    }
    public class BackgroundColorSearchNearby
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class ForegroundColorSearchNearby
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class IconSearchNearbySearchNearby
    {
        public ForegroundColorSearchNearby foregroundColor { get; set; }
        public BackgroundColorSearchNearby backgroundColor { get; set; }
        public string res { get; set; }
    }

    public class ProductAtStopSearchNearby
    {
        public IconSearchNearbySearchNearby icon { get; set; }
        public OperatorInfoSearchNearby operatorInfo { get; set; }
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

    public class StopLocationSearchNearby
    {
        public LocationNotesSearchNearby LocationNotes { get; set; }
        public List<ProductAtStopSearchNearby> productAtStop { get; set; }
        public List<string> altId { get; set; }
        public int timezoneOffset { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public bool isMainMast { get; set; }
        public string name { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public int weight { get; set; }
        public int dist { get; set; }
        public int products { get; set; }
        public string minimumChangeDuration { get; set; }
        public List<string> mainMastAltId { get; set; }
        public MainMastSearchNearby mainMast { get; set; }
        public bool? hasMainMast { get; set; }
        public string mainMastId { get; set; }
        public string mainMastExtId { get; set; }
        public double? mainMastLon { get; set; }
        public double? mainMastLat { get; set; }
        public bool? entry { get; set; }
    }

    public class MainMastSearchNearby
    {
        public LocationNotesSearchNearby LocationNotes { get; set; }
        public List<string> altId { get; set; }
        public int timezoneOffset { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public bool isMainMast { get; set; }
        public string name { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public int products { get; set; }
        public bool meta { get; set; }
    }

    public class StopLocationOrCoordLocationSearchNearby
    {
        public StopLocationSearchNearby StopLocation { get; set; }
    }

    public class TechnicalMessageSearchNearby
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesSearchNearby
    {
        public List<TechnicalMessageSearchNearby> TechnicalMessage { get; set; }
    }

    public class OperatorInfoSearchNearby
    {
        public string name { get; set; }
        public string nameS { get; set; }
        public string nameN { get; set; }
        public string nameL { get; set; }
        public string id { get; set; }
    }

    public class LocationNoteSearchNearby
    {
        public string value { get; set; }
        public string key { get; set; }
        public string type { get; set; }
        public string txtN { get; set; }
    }

    public class LocationNotesSearchNearby
    {
        public List<LocationNoteSearchNearby> LocationNote { get; set; }
    }

}
