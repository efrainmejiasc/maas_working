using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.Entities
{
    public class IdentificationType
    {
        public int Id { get; set; }              // serial4 → int
        public string Name { get; set; } = null!; // varchar(30) → string

        // 🔗 Relaciones (ejemplo: un tipo de identificación puede estar en muchos Purchases o Payments)
        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
