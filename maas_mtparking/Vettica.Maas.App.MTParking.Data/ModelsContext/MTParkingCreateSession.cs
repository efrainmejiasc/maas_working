

namespace Vettica.Maas.App.MTParking.Data.ModelsContext;

/// <summary>
/// Esta tabla almacena información sobre: Notificación enviada cuando un vehículo identificado accede al lugar de estacionamiento.
/// </summary>
public partial class MTParkingCreateSession
{
    /// <summary>
    /// Identificador autogenerado para cada sesión de estacionamiento.
    /// </summary>
    public int MTParkingCreateSessionId { get; set; }

    /// <summary>
    /// Identificador de la sesión de estacionamiento.
    /// </summary>
    public string SessionId { get; set; }

    /// <summary>
    /// Identificador de la ubicación de estacionamiento.
    /// </summary>
    public string PlaceId { get; set; }

    /// <summary>
    /// Nombre del estacionamiento.
    /// </summary>
    public string PlaceName { get; set; }

    /// <summary>
    /// Marca de tiempo UTC cuando comenzó la actividad.
    /// </summary>
    public DateTime? ActualStart { get; set; }

    /// <summary>
    /// Tipo de credencial utilizada para identificar el vehículo.
    /// </summary>
    public string CredentialType { get; set; }

    /// <summary>
    /// Valor de la credencial identificada.
    /// </summary>
    public string LocalIdentifier { get; set; }

    /// <summary>
    /// Fecha y hora en que se creó el registro.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Valor de notificacion de final de session.
    /// </summary>
    public bool EndedSession { get; set; }

    /// <summary>
    /// Nombre del aliado.
    /// </summary>
    public string Ally { get; set; }

    /// <summary>
    /// Monto preautorizado.
    /// </summary>
    public decimal? Amount { get; set; }

    /// <summary>
    /// Identificador del pago interno para auditoria.
    /// </summary>
    public string MaasAppId { get; set; }

    public virtual MTParkingEndedSession MTParkingEndedSession { get; set; }
}
