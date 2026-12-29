using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;

namespace Vettica.Maas.App.BankCo.Dtos.Application.Request
{
    public class RSIRenewRequestDto : BankCoRSIRenewRequestDto
    {
        public string identificationNumber { get; set; }
        public string firmWareMobile { get; set; }
        public string ip { get; set; }
    }
}
