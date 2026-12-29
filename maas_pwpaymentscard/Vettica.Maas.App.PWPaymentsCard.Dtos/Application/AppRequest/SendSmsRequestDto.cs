using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class SendSmsRequestDto
    {

        public string phoneNumber { get; set; }
        public bool typeSms { get; set; }
        public int module { get; set; }
    }

}
