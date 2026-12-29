namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

/// <summary>
/// Esta tabla almacena información sobre solicitudes fallidas en el sistema.
/// </summary>
public partial class PWRequestFailed
{
    /// <summary>
    /// Identificador único para cada registro de solicitud fallida.
    /// </summary>
    public int PwRequestFailedId { get; set; }

    /// <summary>
    /// Carga de la solicitud que falló.
    /// </summary>
    public string Payload { get; set; }

    /// <summary>
    /// Código de respuesta HTTP asociado con la solicitud fallida.
    /// </summary>
    public string PwHttpCodeResponse { get; set; }

    /// <summary>
    /// Datos de respuesta HTTP asociados con la solicitud fallida.
    /// </summary>
    public string PwHttpResponseData { get; set; }

    /// <summary>
    /// Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Identificador de usuario en Cognito asociado con la orden.
    /// </summary>
    public string CognitoUserId { get; set; }
}
