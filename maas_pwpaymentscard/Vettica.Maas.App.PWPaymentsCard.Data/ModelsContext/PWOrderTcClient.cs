namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

/// <summary>
/// Esta tabla almacena información sobre órdenes de clientes en el sistema.
/// </summary>
public partial class PWOrderTcClient
{
    /// <summary>
    /// Identificador único para cada orden de cliente en la tabla.
    /// </summary>
    public int PwOrderTcClientId { get; set; }

    /// <summary>
    /// Referencia asociada a la orden, PWTransaction.PwResponseTransactionId
    /// </summary>
    public string Reference { get; set; }

    /// <summary>
    /// Descripción de la orden.
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Cantidad de cuotas asociadas a la orden.
    /// </summary>
    public int? Installments { get; set; }

    /// <summary>
    /// Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Identificador de usuario en Cognito asociado con la orden.
    /// </summary>
    public string CognitoUserId { get; set; }

    /// <summary>
    /// UUID de la respuesta PW asociada a la orden.
    /// </summary>
    public string PwResponseUuid { get; set; }

    /// <summary>
    /// Estado de la respuesta PW asociada a la orden.
    /// </summary>
    public string PwResponseStatus { get; set; }

    /// <summary>
    /// Cliente asociado a la respuesta PW de la orden.
    /// </summary>
    public string PwResponseClient { get; set; }

    /// <summary>
    /// UUID del cliente asociado a la respuesta PW de la orden.
    /// </summary>
    public string PwResponseClientUuid { get; set; }

    /// <summary>
    /// Monto asociada a la respuesta PW de la orden.
    /// </summary>
    public decimal? PwResponseAmount { get; set; }

    /// <summary>
    /// Indica si la orden ha sido pagada o no en la respuesta PW.
    /// </summary>
    public bool? PwResponsePaid { get; set; }

    /// <summary>
    /// Hash de validación de la respuesta PW asociada a la orden.
    /// </summary>
    public string PwResponseValidationHash { get; set; }

    /// <summary>
    /// Indica si es una orden con pago preautorizado
    /// </summary>
    public bool Deferred { get; set; }

    /// <summary>
    /// Indica mensaje de respuesta desde PaymentsWay.
    /// </summary>
    public string PwMessageResponse { get; set; }

    /// <summary>
    /// Indica código de respuesta desde PaymentsWay.
    /// </summary>
    public int? PwCodeResponse { get; set; }
}
