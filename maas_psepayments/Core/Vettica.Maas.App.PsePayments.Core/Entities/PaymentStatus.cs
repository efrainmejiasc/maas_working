using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.Entities
{
    public class PaymentStatus
    {
        public int Id { get; set; }                // serial4 → int
        public string PwStatusCode { get; set; } = null!; // varchar → string
        public DateTime CreateDate { get; set; }   // timestamp → DateTime
        public string Name { get; set; } = null!;
        public string DisplayName { get; set; } = null!;

        // 🔗 Relaciones (ejemplo: un status puede estar en muchos Payments)
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
