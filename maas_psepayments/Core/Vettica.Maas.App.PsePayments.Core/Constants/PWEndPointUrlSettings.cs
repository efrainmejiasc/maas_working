using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.Constants
{
    public class PWEndPointUrlSettings
    {
        public string UrlBase { get; set; }
        public string BankListPSE { get; set; }

        public string GetStatusTransactionPSE { get; set; }
        public string CreateTransactionPSE { get; set; }
    }
}
