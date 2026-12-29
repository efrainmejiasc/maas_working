

namespace Vettica.Maas.App.MTParking.Data.ModelsContext;

/// <summary>
/// Esta tabla almacena información sobre: Notificación enviada cuando el vehículo sale del lugar de estacionamiento.
/// </summary>
public partial class MTParkingEndedSession
{
    /// <summary>
    /// Identificador autogenerado para cada registro.
    /// </summary>
    public int MTParkingEndedSessionId { get; set; }

    /// <summary>
    /// Identificador de la sesión de estacionamiento.
    /// </summary>
    public string SessionId { get; set; }

    /// <summary>
    /// Identificador de la ubicación de estacionamiento.
    /// </summary>
    public string PlaceId { get; set; }

    /// <summary>
    /// Identificador único de la cotización.
    /// </summary>
    public string QuoteId { get; set; }

    /// <summary>
    /// Marca de tiempo UTC cuando comenzó la actividad.
    /// </summary>
    public DateTime? ActualStart { get; set; }

    /// <summary>
    /// Marca de tiempo UTC cuando terminó la actividad.
    /// </summary>
    public DateTime? ActualEnd { get; set; }

    /// <summary>
    /// Tipo de credencial utilizada para identificar el vehículo.
    /// </summary>
    public string CredentialType { get; set; }

    /// <summary>
    /// Valor de la credencial identificada.
    /// </summary>
    public string LocalIdentifier { get; set; }

    /// <summary>
    /// Moneda del monto, usando el estándar ISO-4217.
    /// </summary>
    public string Currency { get; set; }

    /// <summary>
    /// Monto pagado por la estancia.
    /// </summary>
    public decimal AmountPaid { get; set; }

    /// <summary>
    /// Monto adeudado por la estancia.
    /// </summary>
    public decimal AmountDue { get; set; }

    /// <summary>
    /// Define inclusion de impuestos.
    /// </summary>
    public bool TaxIncluded { get; set; }

    /// <summary>
    /// Falso si el vehículo es identificado saliendo, Verdadero si se asume por un proceso manual o automático.
    /// </summary>
    public bool AssumedExit { get; set; }

    /// <summary>
    /// Estado del pago.
    /// </summary>
    public string PaymentStatus { get; set; }

    /// <summary>
    /// Identificador del pago interno para auditoria.
    /// </summary>
    public string MaasAppId { get; set; }

    /// <summary>
    /// Fecha y hora en que se creó el registro.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Fecha y hora del pago.
    /// </summary>
    public DateTime PaymentDate { get; set; }

    /// <summary>
    /// Canal de entrada del usuario.
    /// </summary>
    public string ObserverId { get; set; }

    /// <summary>
    /// Nombre del aliado.
    /// </summary>
    public string Ally { get; set; }

    public virtual MTParkingCreateSession MTParkingCreateSession { get; set; }
    public virtual ICollection<MTPaymentOnDemandQuote> MTPaymentOnDemandQuotes { get; set; } = new List<MTPaymentOnDemandQuote>();

}
