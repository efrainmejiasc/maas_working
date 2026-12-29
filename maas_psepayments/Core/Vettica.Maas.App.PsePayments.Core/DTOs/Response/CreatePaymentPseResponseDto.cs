using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.DTOs.Response
{
    public class CreatePaymentPseResponseDto : CommonPropertyResponseDto
    {
        public ResponsePayment data { get; set; }
    }

    public class ResponsePayment
    {
        public string MESSAGE { get; set; }
        public bool STATUS { get; set; }
        public string ID { get; set; }
        public Data DATA { get; set; }
    }
    public class Data
    {
        public string returnCode { get; set; }
        public string errorDetails { get; set; }
        public string trazabilityCode { get; set; }
        public string pseURL { get; set; }
        public int transactionCycle { get; set; }
    }
}
