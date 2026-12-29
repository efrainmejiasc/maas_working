using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class MTSendNotificationPaymentOnDemandRequestDto
    {
        public string cognitoUserId { get; set; }
        public string sessionId { get; set; }
        public string transactionId { get; set; }
        public string maasAppId { get; set; }
    }
}
