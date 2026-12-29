using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class RetrieveJourneyPosRequestDto : CommonPropertyRequestDto
    {
        [JsonIgnore]
        public string accessId { get; set; } 

        // Request ID for identifying the request. String not longer than 256.
        public string requestId { get; set; }

        // Requested response format. Values: xml, json, jsonp
        public string requestFormat { get; set; }

        // JSONP callback function name (if using jsonp format)
        public string jsonpCallback { get; set; }

        // Lower left latitude of the bounding box
        public string llLat { get; set; }

        // Lower left longitude of the bounding box
        public string llLon { get; set; }

        // Upper right latitude of the bounding box
        public string urLat { get; set; }

        // Upper right longitude of the bounding box
        public string urLon { get; set; }

        // Filter for operators (comma-separated list)
        public string operators { get; set; }

        // Decimal value for product classes (bitmask)
        public string products { get; set; }

        // Filter trips by attribute codes (comma-separated list)
        public string attributes { get; set; }

        // Filter journeys by one or more journey IDs (comma-separated list)
        public string jid { get; set; }

        // Filter journeys by lines (comma-separated list)
        public string lines { get; set; }

        // Filter journeys by infotexts (comma-separated list)
        public string infotexts { get; set; }

        // Maximum number of journeys in response. Default is 1000.
        public string maxJny { get; set; } 

        // Size of interval in milliseconds for journey positions. Default is 30000.
        public string periodSize { get; set; }

        // Size of interval steps in milliseconds. Default is 2000.
        public string periodStep { get; set; }

        // Day of operation.
        public string date { get; set; }

        // Time the service operates according to scheduled data.
        public string time { get; set; }

        // Position calculation mode (CALC, CALC_REPORT, REPORT_ONLY). Default is REPORT_ONLY.
        public string positionMode { get; set; } = "REPORT_ONLY";
        public string cognitoUserId { get; set; }
    }
}
