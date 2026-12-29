using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.DTOs.Response
{
    public class GetPaymentStatusResponseDto : CommonPropertyResponseDto
    {
        public StatusDto Status { get; set; }
        public string CardNumber { get; set; }
        public string CustomerPhone { get; set; }
        public string PaymentType { get; set; }
        public int RechargedAmount { get; set; }
        public int CostAmount { get; set; }
        public int TotalAmount { get; set; }
        public DateTime CreatedDate { get; set; }
        public string BankName { get; set; }
    }

    public class StatusDto
    {
        public string Display { get; set; }
        public int Id { get; set; }
    }
}
