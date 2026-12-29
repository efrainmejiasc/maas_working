using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    public class APNotificationPaymentRequestDto
    {
        public string PlaceId { get; set; }
        public string SessionId { get; set; }
        public string PaymentId { get; set; }
        public bool RequiresInvoice { get; set; }
        public APPaymentRequest Payment { get; set; }
        public APCustomerRequest Customer { get; set; }
 
    }
    public class APPaymentRequest
    {
        public DateTime DateCollected { get; set; }
        public DateTime StartPeriodCovered { get; set; }
        public DateTime EndPeriodCovered { get; set; }
        public string Currency { get; set; }
        public bool TaxIncluded { get; set; }
        public List<APPaymentLineRequest> PaymentLines { get; set; }
    }

    public class APPaymentLineRequest
    {
        public string Type { get; set; }  // Ejemplo: BASE, SURCHARGE, VALIDATION
        public decimal Amount { get; set; }
    }

    public class APCustomerRequest
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string IdentificationType { get; set; }
        public string IdentificationValue { get; set; }
        public string Email { get; set; }
    }
}
