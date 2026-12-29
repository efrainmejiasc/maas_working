using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    public class SendNotificationPaymentOnDemandRequestDto :  CommonPropertyRequestAppDto
    {
        [Required]
        public string sessionId { get; set; }
        [Required]
        public string transactionId { get; set; }
        [Required]
        public string maasAppId { get; set; }
    }
}
