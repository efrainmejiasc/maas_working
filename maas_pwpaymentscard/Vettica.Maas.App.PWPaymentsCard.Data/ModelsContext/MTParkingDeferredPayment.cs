using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext
{
    public class MTParkingDeferredPayment
    {
        /// <summary>
        /// Identificador único autoincremental del pago diferido
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MTParkingDeferredPaymentId { get; set; }

        /// <summary>
        /// ID único de la sesión de estacionamiento
        /// </summary>
        public string SessionId { get; set; }

        /// <summary>
        /// Monto total del pago (hasta 99,999,999.99)
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Monto diferido pendiente de pago (hasta 99,999,999.99)
        /// </summary>
        public decimal AmountDeferred { get; set; }

        /// <summary>
        /// Identificador de la aplicación MaaS que generó el pago
        /// </summary>
        public string MaasAppId { get; set; }

        /// <summary>
        /// Estado actual del pago (ej: PENDING, PAID, FAILED, CANCELLED)
        /// </summary>
        public string PaymentStatus { get; set; }

        /// <summary>
        /// UUID único identificador de la orden de pago
        /// </summary>
        public string OrderUuid { get; set; }

        /// <summary>
        /// ID de la transacción en el sistema de pagos
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// Fecha y hora de creación del registro
        /// </summary>
        public DateTime CreateDate { get; set; }

        /// <summary>
        /// Identificador cognito AWS
        /// </summary>
        public string CognitoUserId { get; set; }

        /// <summary>
        /// Identificador de la tarjeta
        /// </summary>
        public int PwCustomerCardId { get; set; }


        /// <summary>
        /// Operador tercero
        /// </summary>
        public string Ally { get; set; }
    }

}
