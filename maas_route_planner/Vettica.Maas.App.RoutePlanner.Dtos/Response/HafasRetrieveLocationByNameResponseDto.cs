using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    //public class HafasRetrieveLocationByNameResponseBaseDto : CommonPropertyResponseDto
    //{
        
    //}

    public sealed class HafasRetrieveLocationByNameResponseDto : CommonPropertyResponseDto
    {
        public RetrieveLocationByName data { get; set; }
    }

    public sealed class HafasRetrieveLocationByNameResponseAtributteDto : CommonPropertyResponseDto
    {
       public RetrieveLocationByNameAtributte data { get; set; }
    }


    public class RetrieveLocationByNameBase
    {
        public TechnicalMessagesLocationByName TechnicalMessages { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public string requestId { get; set; }

        public string errorCode { get; set; }
        public string errorText { get; set; }
        public string internalErrorCode { get; set; }
    }

    public class RetrieveLocationByName : RetrieveLocationByNameBase
    {
        public List<StopLocationOrCoordLocationByName> stopLocationOrCoordLocation { get; set; }
    }

    public class RetrieveLocationByNameAtributte : RetrieveLocationByNameBase
    {
        public List<StopLocationOrCoordLocationByNameAttribute> stopLocationOrCoordLocation { get; set; }
    }


    public class LocationNoteLocationByName
    {
        public string value { get; set; }
        public string key { get; set; }
        public string type { get; set; }
        public string txtN { get; set; }
    }

    public class LocationNotesLocationByName
    {
        public List<LocationNoteLocationByName> LocationNote { get; set; }
    }


    public class StopLocationOrCoordLocationByName
    {
        public StopLocationLocationByName StopLocation { get; set; }
        public CoordLocationByName CoordLocation { get; set; }

    }

    public class StopLocationOrCoordLocationByNameAttribute
    {
        public StopLocationLocationByName StopLocation { get; set; }
    }

    public class CoordLocationByName
    {
        public IconLocationByName icon { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public int alt { get; set; }
    }

    public class TechnicalMessageLocationByName
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesLocationByName
    {
        public List<TechnicalMessageLocationByName> TechnicalMessage { get; set; }
    }

    public class CoordLocationLocationByName
    {
        public IconLocationByName icon { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public int alt { get; set; }
    }

    ///////////////////////////
    ///

    public class BackgroundColorLocationByName
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class ForegroundColorLocationByName
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class IconLocationByName
    {
        public ForegroundColorLocationByName foregroundColor { get; set; }
        public BackgroundColorLocationByName backgroundColor { get; set; }
        public string res { get; set; }
    }

    public class ProductAtStopLocationByName
    {
        public IconLocationByName icon { get; set; }
        public OperatorInfoLocationByName operatorInfo { get; set; }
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

    public class OperatorInfoLocationByName
    {
        public string name { get; set; }
        public string nameS { get; set; }
        public string nameN { get; set; }
        public string nameL { get; set; }
        public string id { get; set; }
        public string url { get; set; }
    }

    public class StopLocationLocationByName
    {
        public List<ProductAtStopLocationByName> productAtStop { get; set; }
        public List<string> altId { get; set; }
        public int timezoneOffset { get; set; }
        public string id { get; set; }
        public string extId { get; set; }
        public string name { get; set; }
        public double lon { get; set; }
        public double lat { get; set; }
        public int weight { get; set; }
        public int products { get; set; }
        public string minimumChangeDuration { get; set; }
        public bool? isMainMast { get; set; }
        public bool? meta { get; set; }
        public LocationNotesLocationByName LocationNotes { get; set; }
    }

    public class StopLocationOrCoordLocationLocationByName
    {
        public StopLocationLocationByName StopLocation { get; set; }
    }


    public class LocationNotes2LocationByName
    {

        public List<LocationNote2LocationByName> LocationNote { get; set; } = new List<LocationNote2LocationByName>();
    }

    public class LocationNote2LocationByName
    {
        public string Value { get; set; } 
        public string Key { get; set; } 
        public string Type { get; set; } 
        public string TxtN { get; set; } 
    }
}
