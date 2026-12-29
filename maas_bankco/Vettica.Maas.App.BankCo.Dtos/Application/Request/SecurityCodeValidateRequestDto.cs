using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;

namespace Vettica.Maas.App.BankCo.Dtos.Application.Request
{
    public class SecurityCodeValidateRequestDto
    {
        public string ip { get; set; }
        public string firmwareMobil { get; set; }
        public string documentNumber { get; set; }
        public BankCoSecurityCodeValidateRequestData Data { get; set; }
    }
}
