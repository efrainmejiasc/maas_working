using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Dtos.Response.AppResponse
{
    public class SendSmsResponseDto : CommonPropertyResponseDto
    {
        public DateTime dateResponse { get; set; }
    }
}
