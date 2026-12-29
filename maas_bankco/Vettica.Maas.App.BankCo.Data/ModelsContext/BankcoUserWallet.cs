namespace Vettica.Maas.App.BankCo.Data.ModelsContext;

/// <summary>
/// Tabla de usuarios de BALM
/// </summary>
public partial class BankcoUserWallet
{
    /// <summary>
    /// Número de firmware móvil
    /// </summary>
    public string FirmwareMobile { get; set; }

    /// <summary>
    /// Primer nombre
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Primer apellido
    /// </summary>
    public string SurName { get; set; }

    /// <summary>
    /// Tipo de documento
    /// </summary>
    public string DocumentType { get; set; }

    /// <summary>
    /// Numero de documento
    /// </summary>
    public string DocumentNumber { get; set; }

    /// <summary>
    /// Fecha Nacimiento
    /// </summary>
    public DateTime? BirthDate { get; set; }

    /// <summary>
    /// Dirección de correo electronico
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Numero de telefono
    /// </summary>
    public string PhoneNumber { get; set; }

    /// <summary>
    /// Version de terminos y condiciones
    /// </summary>
    public int? ProductTermsVersion { get; set; }

    /// <summary>
    /// Llave de enrolamiento
    /// </summary>
    public string EnrollmentKey { get; set; }

    /// <summary>
    /// Clave de enrolamiento
    /// </summary>
    public string Key { get; set; }

    /// <summary>
    /// Id de relacion BALM-MaasPay
    /// </summary>
    public string RelationShipId { get; set; }

    /// <summary>
    /// Operacion de sincronizacion exitosa
    /// </summary>
    public bool? Syncronization { get; set; }

    /// <summary>
    /// Fecha de creacion del registro
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Fecha de expedicion de documento
    /// </summary>
    public DateOnly? IssuedDate { get; set; }

    /// <summary>
    /// Usuario activo o no activo
    /// </summary>
    public bool UserEnabled { get; set; }

    /// <summary>
    /// Clave Cifrada
    /// </summary>
    public string PinPassword { get; set; }

    /// <summary>
    /// IdUserWallet
    /// </summary>
    public int IdUserWallet { get; set; }

    /// <summary>
    /// Account Number Masked
    /// </summary>
    public string NumberMasked{ get; set; }

    /// <summary>
    /// Cognito User Id
    /// </summary>
    public Guid? CognitoUserId { get; set; }

    /// <summary>
    /// Contador de inicios de sesion fallidos
    /// </summary>
    public short FailedLoginCounter { get; set; }

    /// <summary>
    /// Fecha fin de bloqueo de usuario
    /// </summary>
    public DateTime? UserLockEndDate { get; set; }

    /// <summary>
    /// Dirección de correo electronico no privada (no Apple)
    /// </summary>
    public string EmailNoPrivate { get; set; }

    /// <summary>
    /// Fecha de creacion de la aceptacion de TyC
    /// </summary>
    public DateTime? TyCAcceptanceDate { get; set; }
}