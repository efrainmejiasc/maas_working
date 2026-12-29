using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.POCO
{
    public class CreateTransactionService
    {
        public int amount { get; set; }
        public string PersonType { get; set; } = string.Empty;
        public int identification_type { get; set; } = 1;
        public string Documento { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public long Celular { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public string external_order { get; set; } = string.Empty;
        public string CodigoBanco { get; set; } = string.Empty;
        public string NombreBanco { get; set; } = string.Empty;
        public string entityurl { get; set; } = string.Empty;
        public int terminal_id { get; set; }
        public int form_id { get; set; }
        public string ip { get; set; } = string.Empty;
        public AdditionalDataDto additionalData { get; set; } = new();
    }

    public class AdditionalDataDto
    {
        public string? CualquierCosa { get; set; } = null;
    }
}
