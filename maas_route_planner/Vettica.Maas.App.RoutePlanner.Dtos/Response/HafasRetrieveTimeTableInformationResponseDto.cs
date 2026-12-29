using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response
{
    public class HafasRetrieveTimeTableInformationResponseDto : CommonPropertyResponseDto
    {
        public  RetrieveTimeTableInformationResponse data { get; set; }
    }

    public class RetrieveTimeTableInformationResponse
    {
        public List<TimetableInfoResponse> TimetableInfo { get; set; }
        public TechnicalMessagesTimeTableInformationResponse TechnicalMessages { get; set; }
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public DateTime planRtTs { get; set; }
        public string requestId { get; set; }
        public string begin { get; set; }
        public string end { get; set; }

        public string errorCode { get; set; }
        public string errorText { get; set; }
        public string internalErrorCode { get; set; }
    }
    public class TechnicalMessageTimeTableInformationResponse
    {
        public string value { get; set; }
        public string key { get; set; }
    }

    public class TechnicalMessagesTimeTableInformationResponse
    {
        public List<TechnicalMessageTimeTableInformationResponse> TechnicalMessage { get; set; }
    }

    public class TimetableInfoResponse
    {
        public string poolId { get; set; }
        public string date { get; set; }
        public string time { get; set; }
        public string ident { get; set; }
        public string comment { get; set; }
        public string type { get; set; }
        public string begin { get; set; }
        public string end { get; set; }
    }
}
