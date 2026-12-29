using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Data.ModelsContext
{
    /// <summary>
    /// Tabla principal que almacena los registros de facturas de pagos contables para el sistema MAAS. Registra transacciones financieras con sus detalles completos.
    /// </summary>
    public class MTAccountingPaymentInvoice
    {
        /// <summary>
        /// Identificador único autogenerado de la factura de pago. Llave primaria de la tabla.
        /// </summary>
        public int MTAccountingPaymentInvoiceId { get; set; }

        /// <summary>
        /// Identificador del usuario en el sistema. Relacionado con la tabla de usuarios.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Identificador único del usuario en AWS Cognito (autenticación). Puede ser nulo para usuarios no autenticados via Cognito.
        /// </summary>
        public string CognitoUserId { get; set; }

        /// <summary>
        /// Identificador único de la sesión de pago. Usado para rastrear transacciones en múltiples pasos.
        /// </summary>
        public string SessionId { get; set; }

        /// <summary>
        /// Concepto o tipo de pago. 
        /// </summary>
        public int PaymentConcept { get; set; } // 5

        /// <summary>
        /// Monto total de la transacción. Incluye impuestos y comisiones.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Subtotal antes de impuestos y descuentos. Base calculada para aplicaciones fiscales.
        /// </summary>
        public decimal SubTotal { get; set; }

        /// <summary>
        /// Base imponible para cálculo de IVA. Monto sobre el cual se aplican impuestos.
        /// </summary>
        public decimal Totalbase { get; set; }

        /// <summary>
        /// Monto de descuento aplicado a la transacción. Puede ser por promociones o cupones.
        /// </summary>
        public decimal Discount { get; set; }

        /// <summary>
        /// Comisión aplicada por la plataforma o gateway de pago.
        /// </summary>
        public decimal Commission { get; set; }

        /// <summary>
        /// Fecha y hora del pago en formato string. Usualmente en formato ISO 8601.
        /// </summary>
        public DateTime? PaymentDate { get; set; }

        /// <summary>
        /// Método de pago utilizado.
        /// </summary>
        public int PaymentMethod { get; set; } // 7

        /// <summary>
        /// Referencia única del pago. Generalmente proporcionada por el gateway de pagos. Único en el sistema.
        /// </summary>
        public string Reference { get; set; }

        /// <summary>
        /// Fecha y hora de expiración del pago. Si no se completa antes de esta fecha, la transacción se cancela.
        /// </summary>
        public DateTime ExpirationDate { get; set; }

        /// <summary>
        /// Fecha y hora de creación del registro. Se establece automáticamente al insertar.
        /// </summary>
        public DateTime CreateDate { get; set; }

        /// <summary>
        /// Mensaje de respuesta HTTP recibido del gateway de pagos. Contiene detalles de la transacción.
        /// </summary>
        public string HttpMessageResponse { get; set; }

        /// <summary>
        /// Código de estado HTTP de la respuesta del gateway de pagos. Ej: 200=OK, 400=Error, etc.
        /// </summary>
        public int? HttpCodeResponse { get; set; }

        /// <summary>
        /// Json de la solicitud.
        /// </summary>
        public string PayloadRequest { get; set; }
    }
}
