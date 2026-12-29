namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

/// <summary>
/// Esta tabla almacena información sobre transacciones realizadas en el sistema.
/// </summary>
public partial class PWTransaction
{
    /// <summary>
    /// Identificador único para cada transacción en la tabla.
    /// </summary>
    public int PwTransactionId { get; set; }

    /// <summary>
    /// Identificador de la persona asociada a la transacción en la respuesta.
    /// </summary>
    public string PwResponsePersonId { get; set; }

    /// <summary>
    /// Identificador UUID de orden asociado a la transacción.
    /// </summary>
    public string Order { get; set; }

    /// <summary>
    /// Identificador de la Transaccion MaasApp asociada a la transacción.
    /// </summary>
    public string MaasAppId { get; set; }

    /// <summary>
    /// Monto de la transacción.
    /// </summary>
    public decimal? Amount { get; set; }

    /// <summary>
    /// Código de la moneda utilizada en la transacción.
    /// </summary>
    public string CurrencyCode { get; set; }

    /// <summary>
    /// Datos adicionales relacionados con la transacción.
    /// </summary>
    public string AdditionalData { get; set; }

    /// <summary>
    /// Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Dirección IP asociada con la transacción.
    /// </summary>
    public string Ip { get; set; }

    /// <summary>
    /// Identificador de usuario en Cognito asociado con la transacción.
    /// </summary>
    public string CognitoUserId { get; set; }

    /// <summary>
    /// Identificador de la respuesta PW asociada a la transacción.
    /// </summary>
    public string PwResponseTransactionId { get; set; }

    /// <summary>
    /// Estado de la respuesta PW asociada a la transacción.
    /// </summary>
    public bool? PwResponseStatus { get; set; }

    /// <summary>
    /// Hash de validación de la respuesta PW asociada a la transacción.
    /// </summary>
    public string PwResponseValidationHash { get; set; }

    /// <summary>
    /// Indica si la transaccion deriva de una anterior
    /// </summary>
    public string ParentPwTransactionId { get; set; }

    /// <summary>
    /// Indica nombre del servicio MaasApp
    /// </summary>
    public string ModuleName { get; set; }
}
