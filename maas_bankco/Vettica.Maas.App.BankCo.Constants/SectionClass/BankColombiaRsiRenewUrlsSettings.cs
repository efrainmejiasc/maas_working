using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.BankCo.Constants.SectionClass.Base;

namespace Vettica.Maas.App.BankCo.Constants.SectionClass
{
    public class BankColombiaRsiRenewUrlsSettings : ApiSettings
    {
        public string UrlRsiAuthentication { get; set; }
        public string UrlRsiRenew { get; set; }
    }
}
