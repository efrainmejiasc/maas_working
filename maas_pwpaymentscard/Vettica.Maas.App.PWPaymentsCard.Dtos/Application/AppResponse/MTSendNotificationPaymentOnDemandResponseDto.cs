using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    public class MTSendNotificationPaymentOnDemandResponseDto : CommonPropertyResponseDto
    {
        public SendNotificationPaymentOnDemandResponse data { get; set; }

    }
    public class SendNotificationPaymentOnDemandResponse
    {
        public string? sessionId { get; set; }
        public string? ally { get; set; }
    }
}
