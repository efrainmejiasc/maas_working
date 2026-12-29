using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    public class ICNotificationPaymentRequestDto
    {
        public string placeId { get; set; }
        public string sessionId { get; set; }
        public string localIdentifier { get; set; }
    }
}
