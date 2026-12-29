namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    public class SessionInvoiceNotificationRequestDto
    {
        /// <summary>
        /// Identificador del derecho asignado asociado a la sesión de estacionamiento.
        /// </summary>
        /// <remarks>
        /// Representa el identificador único del derecho o permiso de estacionamiento 
        /// que ha sido asignado para esta sesión específica.
        /// </remarks>
        public string assignedRightId { get; set; }

        /// <summary>
        /// Identificador de la sesión de estacionamiento.
        /// </summary>
        /// <remarks>
        /// Es un valor único que identifica de manera específica la sesión de estacionamiento
        /// para la cual se genera la factura.
        /// </remarks>
        public string sessionId { get; set; }
        /// <summary>
        /// Identificador del pago asociado a la factura.
        /// </summary>
        /// <remarks>
        /// Representa el identificador único del proceso de pago que está siendo facturado.
        /// Este valor enlaza la factura con la transacción de pago específica.
        /// </remarks>
        public string paymentId { get; set; }

        /// <summary>
        /// Información detallada de la factura generada.
        /// </summary>
        /// <remarks>
        /// Contiene todos los datos relacionados con la factura electrónica o documento
        /// fiscal generado para la sesión de estacionamiento.
        /// </remarks>
        public Invoice invoice { get; set; }
    }

    public class Invoice
    {
        /// <summary>
        /// Sistema o plataforma de facturación utilizada.
        /// </summary>
        /// <remarks>
        /// Identifica el sistema de facturación electrónica o la plataforma que generó
        /// la factura (ej: SAP, sistema tributario local, plataforma interna, etc.).
        /// </remarks>
        public string invoiceSystem { get; set; }

        /// <summary>
        /// Número de factura asignado por el sistema de facturación.
        /// </summary>
        /// <remarks>
        /// Número único y consecutivo asignado a la factura, según la secuencia del sistema
        /// de facturación utilizado. Este valor es requerido para validación fiscal.
        /// </remarks>
        public string invoiceNumber { get; set; }

        /// <summary>
        /// Código único de la factura para validación.
        /// </summary>
        /// <remarks>
        /// Código alfanumérico que permite la validación de la autenticidad de la factura
        /// ante las autoridades tributarias o el sistema emisor.
        /// </remarks>
        public string invoiceCode { get; set; }

        /// <summary>
        /// URL para acceder a la factura electrónica.
        /// </summary>
        /// <remarks>
        /// Enlace web donde se puede visualizar, descargar o validar la factura electrónica
        /// en formato digital.
        /// </remarks>
        public string invoiceUrl { get; set; }


        /// <summary>
        /// Identificador único interno de la factura.
        /// </summary>
        /// <remarks>
        /// Identificador único asignado por el sistema para gestionar la factura
        /// internamente, que puede diferir del número de factura visible.
        /// </remarks>
        public string invoiceId { get; set; }

        /// <summary>
        /// Código QR de la factura para validación rápida.
        /// </summary>
        /// <remarks>
        /// Imagen en formato QR code que contiene información codificada de la factura
        /// para permitir su rápida validación y verificación mediante escaneo.
        /// </remarks>
        public string qrCode { get; set; }
    }
}
