using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Dtos.Response.AppResponse
{
    public class ICAuthorizationTokenResponseDto : CommonPropertyResponseDto
    {
        public ICAuthorizationTokenResponse data { get; set; }
    }

    public class ICAuthorizationTokenResponse
    {
        public string token { get; set; }
        public bool mustChangePassword { get; set; }
    }


}
