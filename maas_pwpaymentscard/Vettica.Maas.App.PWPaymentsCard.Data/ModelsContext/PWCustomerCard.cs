using System.ComponentModel.DataAnnotations.Schema;

namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

/// <summary>
/// Esta tabla almacena tarjetas usadas por el cliente.
/// </summary>
public partial class PWCustomerCard
{
    /// <summary>
    /// Identificador único para cada registro de tarjeta.
    /// </summary>
    public int PwCustomerCardId { get; set; }

    /// <summary>
    /// Ultimos cuatro numeros de tarjeta MD5
    /// </summary>
    public string CardLastFourNumber { get; set; }

    /// <summary>
    /// Identificador de usuario en Cognito asociado a la solicitud.
    /// </summary>
    public string CognitoUserId { get; set; }

    /// <summary>
    /// Estado de la tarjeta.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Fecha de creacion del registro.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Fecha de desactivacion de la tarjeta.
    /// </summary>
    public DateTime? RevokeDate { get; set; }

    /// <summary>
    /// Año y mes de expiracion de la tarjeta
    /// </summary>
    public string CardExpiration { get; set; }

    /// <summary>
    /// Franquicia asociada a la tarjeta en la tokenización en la respuesta de PW.
    /// </summary>
    public string PwResponseBrand { get; set; }

    /// <summary>
    /// Banco asociado a la tarjeta en la tokenización en la respuesta de PW.
    /// </summary>
    public string PwResponseBank { get; set; }

    /// <summary>
    /// Token generado en la tokenización en la respuesta de PW.
    /// </summary>
    public string PwResponseToken { get; set; }

    /// <summary>
    /// Tipo de la tarjeta
    /// </summary>
    public string CardType { get; set; }

    /// <summary>
    /// Tarjeta predeterminada para pagos.
    /// </summary>
    public bool DefaultCard { get; set; }

    /// <summary>
    /// Indica si la tarjeta se guardo para pagos preautorizados.
    /// </summary>
    public bool SaveCardSecure { get; set; }

    [NotMapped]
    public string UuidPl { get; set; }
}
