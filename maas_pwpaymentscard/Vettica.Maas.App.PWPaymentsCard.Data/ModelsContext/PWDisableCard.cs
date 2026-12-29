namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

/// <summary>
/// Esta tabla almacena tarjetas desactivadas asociadas a tokenizaciones.
/// </summary>
public partial class PWDisableCard
{
    /// <summary>
    /// Identificador único para cada registro de la desactivacion de tarjeta.
    /// </summary>
    public int PwDisableCarId { get; set; }

    /// <summary>
    /// Id de la tarjeta desactivada
    /// </summary>
    public string CardId { get; set; }

    /// <summary>
    /// Identificador de usuario en Cognito asociado a el requesta a PW.
    /// </summary>
    public string CognitoUserId { get; set; }

    /// <summary>
    /// Estado de respuesta en la desactivacion de la tarjeta.
    /// </summary>
    public bool? PwResponseStatus { get; set; }

    /// <summary>
    /// Mensaje descriptivo de respuesta en la desactivacion de la tarjeta.
    /// </summary>
    public string PwResponseMessage { get; set; }

    /// <summary>
    /// Identificador de la respuesta PW asociada a la transacción.
    /// </summary>
    public string PwResponseTransactionId { get; set; }

    /// <summary>
    /// Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.
    /// </summary>
    public DateTime CreateDate { get; set; }
}
