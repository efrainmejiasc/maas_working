namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

/// <summary>
/// Esta tabla almacena restricciones relacionadas con la adición de tarjetas por parte de usuarios.
/// </summary>
public partial class PWRestrictionAddCard
{
    /// <summary>
    /// Identificador único para cada restricción.
    /// </summary>
    public int PwRestrictionAddCardId { get; set; }

    /// <summary>
    /// Últimos cuatro dígitos del número de la tarjeta.
    /// </summary>
    public string CardLastFourNumber { get; set; }

    /// <summary>
    /// Fecha de expiración de la tarjeta.
    /// </summary>
    public string CardExpiration { get; set; }

    /// <summary>
    /// Identificador del usuario en el sistema Cognito.
    /// </summary>
    public string CognitoUserId { get; set; }

    /// <summary>
    /// Fecha y hora en que se creó el registro.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Número de alertas relacionadas con la restricción.
    /// </summary>
    //public int CountAlert { get; set; }
}
