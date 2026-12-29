namespace Vettica.Maas.App.MTParking.Data.ModelsContext;

/// <summary>
/// Esta tabla almacena información todas las notificaciones provenientes de MITTE
/// </summary>
public partial class MTNotificationSessionRequest
{
    /// <summary>
    /// Identificador autogenerado para cada registro.
    /// </summary>
    public int MTNotificationSessionRequestId { get; set; }

    /// <summary>
    /// Endpoit que recibe la solicitud
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// Contenido de la solicitud
    /// </summary>
    public string Payload { get; set; }

    /// <summary>
    /// Fecha y hora en que se creó el registro.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Nombre del aliado.
    /// </summary>
    public string Ally { get; set; }
}
