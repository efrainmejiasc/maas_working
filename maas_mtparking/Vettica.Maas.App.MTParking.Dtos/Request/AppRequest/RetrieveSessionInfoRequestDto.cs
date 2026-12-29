using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    public class RetrieveSessionInfoRequestDto
    {
        public List<SessionInfoRequest> data { get; set; }
    }

    public class  SessionInfoRequest
    {
          public string maasAppId { get; set; }
          public string? maasAppIdParent { get; set; }
    }
}
