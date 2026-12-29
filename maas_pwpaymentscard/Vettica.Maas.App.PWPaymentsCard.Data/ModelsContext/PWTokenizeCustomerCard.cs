namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

/// <summary>
/// Esta tabla almacena información sobre la tokenización de tarjetas de cliente en el sistema.
/// </summary>
public partial class PWTokenizeCustomerCard
{

    /// <summary>
    /// Identificador único para cada registro de tokenización de tarjeta de cliente.
    /// </summary>
    public int PwTokenizeCustomerCardId { get; set; }

    /// <summary>
    /// Nombre del titular de la tarjeta.
    /// </summary>
    public string CardHolder { get; set; }

    /// <summary>
    /// Indica si los datos de autorización fueron exitosos o no.
    /// </summary>
    public bool? AuthorizeData { get; set; }

    /// <summary>
    /// Identificador de usuario en Cognito asociado con la tokenización de tarjeta de cliente.
    /// </summary>
    public string CognitoUserId { get; set; }

    /// <summary>
    /// Identificador de cliente en la respuesta PW.
    /// </summary>
    public string PwResponseCustomerId { get; set; }

    /// <summary>
    /// Identificador de tokenización asociado con la respuesta PW.
    /// </summary>
    public string PwResponseTokenizeId { get; set; }

    /// <summary>
    /// Token generado en la tokenización en la respuesta de PW.
    /// </summary>
    public string PwResponseToken { get; set; }

    /// <summary>
    /// Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Banco asociado a la tarjeta en la tokenización en la respuesta de PW.
    /// </summary>
    public string PwResponseBank { get; set; }

    /// <summary>
    /// Codigo del pais asociado a la tarjeta en la tokenización en la respuesta de PW.
    /// </summary>
    public string PwResponseCountry { get; set; }

    /// <summary>
    /// Franquicia asociada a la tarjeta en la tokenización en la respuesta de PW.
    /// </summary>
    public string PwResponseBrand { get; set; }


    public string PwResponseTransactionId { get; set; }

    /// <summary>
    /// Ultimos cuatro numeros de la tarjeta.
    /// </summary>
    public string CardLastFourNumber { get; set; }

    /// <summary>
    /// Fecha de expiracion de la tarjeta.
    /// </summary>
    public string CardExpiration { get; set; }

    /// <summary>
    /// Indica si la tarjeta se guardo para pagos preautorizados.
    /// </summary>
    public bool SaveCardSecure { get; set; }
}