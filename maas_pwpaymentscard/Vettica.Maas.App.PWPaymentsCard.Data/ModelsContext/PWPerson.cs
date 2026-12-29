namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

/// <summary>
/// Esta tabla almacena información sobre personas en el sistema.
/// </summary>
public partial class PWPerson
{
    /// <summary>
    /// Identificador único para cada persona en la tabla.
    /// </summary>
    public int PwPersonId { get; set; }

    /// <summary>
    /// El primer nombre de la persona.
    /// </summary>
    public string FirstName { get; set; }

    /// <summary>
    /// El apellido de la persona.
    /// </summary>
    public string LastName { get; set; }

    /// <summary>
    /// Tipo de identificación de la persona, como DNI, NIE, pasaporte, etc.
    /// </summary>
    public string IdenfificationType { get; set; }

    /// <summary>
    /// Número de identificación de la persona.
    /// </summary>
    public string IdentificationNumber { get; set; }

    /// <summary>
    /// Identificador de usuario en Cognito, si está asociado.
    /// </summary>
    public string CognitoUserId { get; set; }

    /// <summary>
    /// Dirección de correo electrónico de la persona.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Número de teléfono de la persona.
    /// </summary>
    public string Phone { get; set; }

    /// <summary>
    /// Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Indica si la persona está habilitada o no en el sistema. Por defecto, se establece en falso.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Identificador de la respuesta de PW asociada a la persona
    /// </summary>
    public string PwResponsePersonId { get; set; }

    /// <summary>
    /// Indica si el usuario ya consumió su cupo extra de 1 tarjeta por deuda true: permite agregar, false: no permite agregar.
    /// </summary>
    public bool RuleAddCardCasePendingPending { get; set; }
}
