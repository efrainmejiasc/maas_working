using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveLocationByProductFilterResponseDto :CommonPropertyResponseDto
    {
        public RetrieveLocationByProductFilter data { get; set; }
    }

    public class RetrieveLocationByProductFilter
    {
        public List<StopLocationOrCoordLocationByProductFilter> stopLocationOrCoordLocation { get; set; }
        public TechnicalMessagesByProductFilter TechnicalMessages { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public string requestId { get; set; }

        public string errorCode { get; set; }
        public string errorText { get; set; }
        public string internalErrorCode { get; set; }
    }

    public class BackgroundColorByProductFilter
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class ForegroundColorByProductFilter
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public string hex { get; set; }
    }

    public class IconByProductFilter
    {
        public ForegroundColorByProductFilter foregroundColor { get; set; }
        public BackgroundColorByProductFilter backgroundColor { get; set; }
        public string res { get; set; }
    }

    public class LocationNoteByProductFilter
    {
        public string value { get; set; }
        public string key { get; set; }
        public string type { get; set; }
        public string txtN { get; set; }
    }

    public class LocationNotesByProductFilter
    {
        public List<LocationNoteByProductFilter> LocationNote { get; set; }
    }

    public class ProductAtStopByProductFilter
    {
        public IconByProductFilter icon { get; set; }
        public OperatorInfoByProductFilter operatorInfo { get; set; }
        public string name { get; set; }
        public string internalName { get; set; }
        public string line { get; set; }
        public string lineId { get; set; }
        public string catOut { get; set; }
        public string cls { get; set; }
        public string catOutS { get; set; }
        public string catOutL { get; set; }
    }
    public class OperatorInfoByProductFilter
    {
        public string name { get; set; }
        public string nameS { get; set; }
        public string nameN { get; set; }
        public string nameL { get; set; }
        public string id { get; set; }
    }

    public class StopLocationByProductFilter
    {
        public LocationNotesByProductFilter LocationNotes { get; set; }
        public List<ProductAtStopByProductFilter> productAtStop { get; set; }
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
    }

    public class StopLocationOrCoordLocationByProductFilter
    {
        public StopLocationByProductFilter StopLocation { get; set; }
    }

    public class TechnicalMessageByProductFilter
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesByProductFilter
    {
        public List<TechnicalMessageByProductFilter> TechnicalMessage { get; set; }
    }
}
