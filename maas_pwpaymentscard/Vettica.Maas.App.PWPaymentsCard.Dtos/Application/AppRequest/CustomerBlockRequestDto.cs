using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class CustomerBlockRequestDto
    {
        public long userId { get; set; }
        public bool allBlocked { get; set; }
        public bool parkingBlocked { get; set; }
        public bool cabifyBlocked { get; set; }
        public string reason { get; set; }
        public string paymentMethod { get; set; }
    }
}
