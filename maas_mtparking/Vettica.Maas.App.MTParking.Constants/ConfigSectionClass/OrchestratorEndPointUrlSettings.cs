using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Constants.ConfigSectionClass
{
    public class OrchestratorEndPointUrlSettings
    {
        public string UrlBase { get; set; }
        public string CreateDeferredPayment { get; set; }
        public string ExecuteDeferredPayment { get; set; }
        public string RetrieveCardClient { get; set; }
        public string PaymentInvoice { get; set; }
        public string SendSms { get; set; }
        public string CustomerBlock { get; set; }
    }
}
