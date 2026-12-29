using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.Entities
{
    public class Payment
    {
        public long Id { get; set; }                   // bigserial → long
        public int PaymentStatusId { get; set; }      // int4 NULL → int?
        public int TotalAmount { get; set; }
        public string BankName { get; set; }
        public string BankCode { get; set; }
        public int TerminalId { get; set; }          // int2 → short
        public int FormId { get; set; }              // int2 → short
        public DateTime CreateDate { get; set; }
        public string CustomerIp { get; set; } = null!;
        public int ClientId { get; set; }
        public long? UserId { get; set; }             // smallint NULL → short?
        public Guid? CognitoUserId { get; set; }
        public string PersonType { get; set; } = null!;
        public int IdentificationTypeId { get; set; }
        public string ExternalOrder { get; set; } = null!;
        public long? TransactionId { get; set; }
        public long PurchaseId { get; set; }
        public DateTime UpdateDate { get; set; }
        public DateTime? ProcessDate { get; set; }
        public long? CusCode { get; set; }

        // 🔗 Navegaciones
        public Client Client { get; set; } = null!;
        public PaymentStatus? PaymentStatus { get; set; }
        public IdentificationType IdentificationType { get; set; } = null!;
    }
}
