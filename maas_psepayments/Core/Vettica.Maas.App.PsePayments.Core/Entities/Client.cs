using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.Entities
{
    public class Client
    {
        public int Id { get; set; }   // smallserial → short (Int16)
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
        public string DisplayName { get; set; } = null!;
        public short FormId { get; set; }   // int2 → short
        public DateTime? CreateDate { get; set; }
        public string Host { get; set; } = null!;
        public string? BucketName { get; set; }

        // 🔗 Relaciones (ejemplo: un cliente puede tener muchos pagos o purchases)
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    }
}
