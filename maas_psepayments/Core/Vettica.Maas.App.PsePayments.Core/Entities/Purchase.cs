using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.Entities
{
    public class Purchase
    {
        public long Id { get; set; }
        public string CardNumber { get; set; } = null!;
        public long? UserId { get; set; }
        public Guid? CognitoUserId { get; set; }
        public string Names { get; set; } = null!;
        public string LastNames { get; set; } = null!;
        public int IdentificationTypeId { get; set; }
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Address { get; set; } = null!;
        public int RechargeAmount { get; set; }
        public string ExternalOrder { get; set; } = null!;
        public int IvaAmount { get; set; }
        public int CostAmount { get; set; }
        public string CustomerIp { get; set; } = null!;
        public string IdentificationNumber { get; set; } = null!;
        public Guid? RechargeId { get; set; }
        public int ClientId { get; set; }
        public DateTime CreateDate { get; set; }

        // 🔗 Relaciones
        public Client Client { get; set; } = null!;
        public IdentificationType? IdentificationType { get; set; }
    }
}
