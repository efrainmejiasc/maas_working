using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Dtos.Request;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface ISendSmsBusiness
    {
        Task<SendSmsResponseDto> SendSmsAsync(SendSmsRequestDto model);
    }
}
