using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.DTOs.Request
{
    public class UpdateStatusRechargeRequestDto
    {
        public string idRecharge { get; set; }
        public string status { get; set; }
    }
}
