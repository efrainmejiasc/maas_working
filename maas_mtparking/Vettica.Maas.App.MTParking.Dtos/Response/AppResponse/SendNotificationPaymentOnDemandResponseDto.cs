using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Dtos.Response.AppResponse
{
    public  class SendNotificationPaymentOnDemandResponseDto : CommonPropertyResponseDto
    {
        public SendNotificationPaymentOnDemandResponse  data { get; set; }
    }

    public class SendNotificationPaymentOnDemandResponse
    {
        public string? sessionId { get; set; }
        public string? ally { get; set; }
    } 
}
