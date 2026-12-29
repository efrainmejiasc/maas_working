using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Data.Models
{
    public class InfoSendNotificationPaymentModel
    {
        public string cognitoUserId { get; set; }
        public string sessionId { get; set; }
        public string placeId { get; set; }
        public string quoteId { get; set; }
        public DateTime issuanceTime { get; set; }
        public string externalId { get; set; }
        public string customerId { get; set; }

        public string type { get; set; }
        public string localIdentifier { get; set; }

        public string transactionId { get; set; }
        public string currency { get; set; }
        public bool taxIncluded { get; set; }

        public double totalAmount { get; set; }

        public string type1 { get; set; }
        public double amount1 { get; set; }
        public string type2 { get; set; }
        public double amount2 { get; set; }

        public string name { get; set; }
        public string surName { get; set; }
        public string identificationType { get; set; }
        public string identificationNumber { get; set; }
        public string email { get; set; }

        public string ally { get; set; }

    }
}
