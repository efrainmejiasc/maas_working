namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

/// <summary>
/// Esta tabla almacena información sobre transacciones reversas en el sistema.
/// </summary>
public partial class PWReverseTransaction
{
    /// <summary>
    /// Identificador único para cada transacción reversa en la tabla.
    /// </summary>
    public int PwReverseTransactionId { get; set; }

    /// <summary>
    /// Identificador de la transacción asociada a la reversa.
    /// </summary>
    public string PwTransactionId { get; set; }

    /// <summary>
    /// Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Identificador de usuario en Cognito asociado con la transacción reversa.
    /// </summary>
    public string CognitoUserId { get; set; }

    /// <summary>
    /// Hash de validación de la respuesta PW asociada al reverso.
    /// </summary>
    public string PwResponseValidationHash { get; set; }

    /// <summary>
    /// Indica si la transaccion fuen exitosa o fallida
    /// </summary>
    public int PwResponseCode { get; set; }

    /// <summary>
    /// Respuesta HTTP de la API PW en caso de error.
    /// </summary>
    public string PwResponseErrorDescription { get; set; }
}
