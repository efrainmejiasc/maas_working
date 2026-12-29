using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    public class SendNotificationPaymentRequestDto : CommonPropertyRequestAppDto
    {
       public  SendNotificationPaymentRequest data { get; set; }
    }

    public class SendNotificationPaymentRequest
    {
        [JsonIgnore]
        public string cognitoUserId { get; set; }
        public string sessionId { get; set; }
        public string placeId { get; set; }
        public string quoteId { get; set; }
        public DateTime issuanceTime { get; set; }
        public string externalId { get; set; }
        public string customerId { get; set; }
        public CustomerSendNotificationPaymentRequest customer { get; set; }
        public CredentialSendNotificationPaymentRequest credentials { get; set; }
        public PaymentSendNotificationPaymentRequest payment { get; set; }
    }

    public class CredentialSendNotificationPaymentRequest
    {
        public string type { get; set; }
        public string localIdentifier { get; set; }
    }

    public class PaymentSendNotificationPaymentRequest
    {
        public string transactionId { get; set; }
        public string currency { get; set; }
        public bool taxIncluded { get; set; }
        public List<PaymentLineSendNotificationPaymentRequest> paymentLine { get; set; }
    }

    public class PaymentLineSendNotificationPaymentRequest
    {
        public string type { get; set; }
        public double amount { get; set; }
    }

    public class CustomerSendNotificationPaymentRequest
    {
        public string name { get; set; }
        public string surName { get; set; }
        public string identificationType { get; set; }
        public string identificationNumber { get; set; }
        public string email { get; set; }
    }

}
