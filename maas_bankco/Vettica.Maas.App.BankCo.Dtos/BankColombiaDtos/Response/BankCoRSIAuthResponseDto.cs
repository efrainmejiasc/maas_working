using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoRSIAuthResponseDto : CommonPropertyResponseDto
    {
        public string identificationNumber { get; set; }
        public MetaRSIAuthResponse meta { get; set; }
        public DataRSIAuthResponse data { get; set; }
    }
    public class DataRSIAuthResponse
    {
        public SecurityRSIAuthResponse security { get; set; }
    }

    public class MetaRSIAuthResponse
    {
        public string _messageId { get; set; }
        public DateTime _requestDateTime { get; set; }
        public string _applicationId { get; set; }
    }
    public class SecurityRSIAuthResponse
    {
        public string enrollmentKey { get; set; }
        public string authenticationLink { get; set; }
        public DateTime expirationDate { get; set; }
    }
}
