using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application
{
    public class SmsSendRequestDto
    {
        public string phoneNumber { get; set; }

        public bool typeSms { get; set; }

        public int module { get; set; }

    }
}
