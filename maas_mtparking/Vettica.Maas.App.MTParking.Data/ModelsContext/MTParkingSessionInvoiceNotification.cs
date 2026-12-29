namespace Vettica.Maas.App.MTParking.Data.ModelsContext;

/// <summary>
/// Almacena notificaciones de facturas asociadas a sesiones de parqueo.
/// </summary>
public partial class MTParkingSessionInvoiceNotification
{
    /// <summary>
    /// Identificador único para cada notificación de factura.
    /// </summary>
    public int MTParkingSessionInvoiceNotificationId { get; set; }

    /// <summary>
    /// Identificador del derecho asignado relacionado con la sesión de parqueo.
    /// </summary>
    public string AssignedRightId { get; set; }

    /// <summary>
    /// Identificador de la sesión de estacionamiento.
    /// </summary>
    public string SessionId { get; set; }

    /// <summary>
    /// Identificador del pago asociado a la notificación.
    /// </summary>
    public string PaymentId { get; set; }

    /// <summary>
    /// Sistema de facturación (por ejemplo, DIAN, SAP).
    /// </summary>
    public string InvoiceSystem { get; set; }

    /// <summary>
    /// Número de la factura emitida.
    /// </summary>
    public string InvoiceNumber { get; set; }

    /// <summary>
    /// Identificador único de la factura en el sistema emisor.
    /// </summary>
    public string InvoiceId { get; set; }

    /// <summary>
    /// URL para acceder a la factura digital.
    /// </summary>
    public string InvoiceUrl { get; set; }

    /// <summary>
    /// Código hash único de la factura.
    /// </summary>
    public string InvoiceCode { get; set; }

    /// <summary>
    /// Código QR en formato base64 o cadena con la información de la factura.
    /// </summary>
    public string QrCode { get; set; }

    /// <summary>
    /// Fecha de creación del registro, asignada automáticamente.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Nombre aliado
    /// </summary>
    public string Ally { get; set; }
}
