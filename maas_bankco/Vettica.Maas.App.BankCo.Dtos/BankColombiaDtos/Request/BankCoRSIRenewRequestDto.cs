using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public class BankCoRSIRenewRequestDto
    {
        public DataRSIGenerateRequest data { get; set; }
    }

    public class AccountRSIGenerateRequest
    {
        public string number { get; set; }
    }

    public class DataRSIGenerateRequest
    {
        public AccountRSIGenerateRequest account { get; set; }
        public SecurityRSIGenerateRequest security { get; set; }
    }

    public class SecurityRSIGenerateRequest
    {
        public string enrollmentKey { get; set; }
        public string code { get; set; }
    }
}
