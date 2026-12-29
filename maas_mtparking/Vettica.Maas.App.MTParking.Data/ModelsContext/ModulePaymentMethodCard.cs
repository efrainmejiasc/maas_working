using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Data.ModelsContext
{
    public class ModulePaymentMethodCard
    {
        /// <summary>
        /// Identificador único autoincremental del módulo de pago
        /// </summary>
        public int ModulePaymentMethodCardId { get; set; }

        /// <summary>
        /// Nombre único del módulo de negocio
        /// </summary>
        public string ModuleName { get; set; }

        /// <summary>
        /// Indica si el módulo de pago está activo y disponible para su uso (true/false)
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// Indica si el módulo acepta solo tarjeta de credito
        /// </summary>
        public bool OnlyCredit { get; set; }

        /// <summary>
        /// Fecha y hora de creación del registro del módulo de pago
        /// </summary>
        public DateTime? CreateDate { get; set; }

       // public virtual ICollection<ModulePaymentMethodUserCard> ModulePaymentMethodUserCards { get; set; } = new List<ModulePaymentMethodUserCard>();

    }
}
