using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.Entities
{
    [Table("queue", Schema = "colas")]
    public class Queue
    {
        public int Id { get; set; }
        public string ExternalOrder { get; set; } = null!;
        public int IdStatus { get; set; }
        public DateTime SystemDate { get; set; }
        public DateTime? BankProcessDate { get; set; }
        public string? PayloadJson { get; set; }
    }
}
