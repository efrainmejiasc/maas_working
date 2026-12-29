namespace Vettica.Maas.App.MTParking.Data.ModelsContext;

/// <summary>
/// Esta tabla almacena información sobre clientes creados en Mitte.
/// </summary>
public partial class MTParkingCustomer
{
    /// <summary>
    /// Identificador autogenerado para cada registro.
    /// </summary>
    public int MTParkingCustomerId { get; set; }

    /// <summary>
    /// Nombre dl cliente.
    /// </summary>
    public string Name { get; set; }
    /// <summary>
    /// Identificador MItte.
    /// </summary>
    public string CustomerId { get; set; }

    /// <summary>
    /// Identificador MaasApp.
    /// </summary>
    public string ExternalId { get; set; }

    /// <summary>
    /// Identificador del Canal.
    /// </summary>
    public string ChannelId { get; set; }

    /// <summary>
    /// Identificador de cognito.
    /// </summary>
    public string CognitoUserId { get; set; }

    /// <summary>
    /// Numero identificacion.
    /// </summary>
    public string LocalIdentifier { get; set; }

    /// <summary>
    /// Tipo de identificacion
    /// </summary>
    public string Type { get; set; }

    /// <summary>
    /// Parquiaderos autoasignados
    /// </summary>
    public bool AutoAssign { get; set; }

    /// <summary>
    /// Cliente activo
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Fecha y hora en que se creó el registro.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Numero de identificacion.
    /// </summary>
    public string IdentificationNumber { get; set; }

    /// <summary>
    /// Tipo de identificacion.
    /// </summary>
    public string IdentificationType { get; set; }

    /// <summary>
    /// Codigo de pais.
    /// </summary>
    public string CountryCode { get; set; }

    /// <summary>
    /// Apellido del cliente.
    /// </summary>
    public string SurName { get; set; }

    /// <summary>
    /// Correo electronico.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Correo electronico.
    /// </summary>
    public string PhoneNumber { get; set; }

    /// <summary>
    /// Nombre personalizado del registro
    /// </summary>
    public string CustomerName { get; set; }
}
