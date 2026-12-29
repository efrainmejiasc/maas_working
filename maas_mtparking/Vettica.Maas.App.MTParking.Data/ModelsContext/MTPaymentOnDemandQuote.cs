

namespace Vettica.Maas.App.MTParking.Data.ModelsContext;

/// <summary>
/// Esta tabla almacena información sobre pagos bajo demanda en Mitte.
/// </summary>
public partial class MTPaymentOnDemandQuote
{
    /// <summary>
    /// Identificador autogenerado para cada registro de pago bajo demanda.
    /// </summary>
    public int MTPaymentOnDemandQuoteId { get; set; }
    /// <summary>
    /// Identificador único del usuario en Cognito.
    /// </summary>
    public string CognitoUserId { get; set; }

    /// <summary>
    /// Identificador del lugar relacionado con la transacción.
    /// </summary>
    public string PlaceId { get; set; }

    /// <summary>
    /// Identificador único de la cotización.
    /// </summary>
    public string QuoteId { get; set; }

    /// <summary>
    /// Fecha y hora de emisión de la cotización en formato ISO 8601.
    /// </summary>
    public string IssuanceTime { get; set; }

    /// <summary>
    /// Identificador devuelto por Mitte al crear el cliente.
    /// </summary>
    public string CustomerId { get; set; }

    /// <summary>
    /// Identificador único de la sesión de pago.
    /// </summary>
    public string SessionId { get; set; }

    /// <summary>
    /// Identificador único de la transacción de pago.
    /// </summary>
    public string MaasAppId { get; set; }

    /// <summary>
    /// Tipo de credencial utilizada (ej. licencia de conducir, pasaporte).
    /// </summary>
    public string CredentialType { get; set; }

    /// <summary>
    /// Identificador local de la credencial.
    /// </summary>
    public string LocalIdentifier { get; set; }

    /// <summary>
    /// Moneda utilizada en la transacción (ej. USD, EUR).
    /// </summary>
    public string Currency { get; set; }

    /// <summary>
    /// Tipo del primer método de pago (ej. tarjeta de crédito, descuento).
    /// </summary>
    public string PaymentType1 { get; set; }

    /// <summary>
    /// Monto del primer método de pago.
    /// </summary>
    public double PaymentAmount1 { get; set; }

    /// <summary>
    /// Tipo del segundo método de pago (ej. tarjeta de crédito, descuento).
    /// </summary>
    public string PaymentType2 { get; set; }

    /// <summary>
    /// Monto del segundo método de pago.
    /// </summary>
    public double PaymentAmount2 { get; set; }

    /// <summary>
    /// Indica si los impuestos están incluidos en el monto total.
    /// </summary>
    public bool TaxIncluded { get; set; }

    /// <summary>
    /// Código de respuesta HTTP recibido al procesar la transacción.
    /// </summary>
    public int? HttpResponseCode { get; set; }

    /// <summary>
    /// Descripción de la respuesta recibida al procesar la transacción.
    /// </summary>
    public string ResponseDescription { get; set; }

    /// <summary>
    /// Fecha y hora de creación del registro en la base de datos.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Nombre aliado.
    /// </summary>
    public string Ally { get; set; }

    public virtual MTParkingEndedSession MTParkingEndedSession { get; set; }
}
