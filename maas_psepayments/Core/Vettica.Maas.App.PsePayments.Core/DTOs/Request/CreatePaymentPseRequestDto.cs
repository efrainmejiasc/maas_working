using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.DTOs.Request
{
    public class CreatePaymentPseRequestDto
    {
        public string Payment_id { get; set; } //external order
        public string AchBankCode { get; set; }
        public string BankName { get; set; }
    }
}
