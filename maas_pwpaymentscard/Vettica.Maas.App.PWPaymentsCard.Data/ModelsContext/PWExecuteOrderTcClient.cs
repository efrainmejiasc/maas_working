namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

/// <summary>
/// Esta tabla almacena información sobre la ejecución de órdenes de cliente en el sistema.
/// </summary>
public partial class PWExecuteOrderTcClient
{
    /// <summary>
    /// Identificador único para cada registro de ejecución de orden de cliente.
    /// </summary>
    public int PwExecuteOrderTcClientId { get; set; }

    /// <summary>
    /// UUID de la orden asociada con la ejecución.
    /// </summary>
    public string OrderUuid { get; set; }

    /// <summary>
    /// UUID de la tarjeta asociada con la ejecución.
    /// </summary>
    //public string CardUuid { get; set; }

    /// <summary>
    /// Identificador de usuario en Cognito asociado con la ejecución de la orden de cliente.
    /// </summary>
    public string CognitoUserId { get; set; }

    /// <summary>
    /// Identificador de transacción asociado con la respuesta PW,  PWTransaction.PwResponseTransactionId.
    /// </summary>
    public string PwResponseTransactionId { get; set; }

    /// <summary>
    /// Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Dirección IP asociada con la ejecución de la orden de cliente.
    /// </summary>
    public string Ip { get; set; }

    /// <summary>
    /// Estado de la respuesta PW asociada con la ejecución de la orden de cliente.
    /// </summary>
    public string PwResponseStatus { get; set; }

    /// <summary>
    /// Hash de validación de la respuesta PW asociada con la ejecución de la orden de cliente.
    /// </summary>
    public string PwResponseValidationHash { get; set; }

    /// <summary>
    /// Codigo de la respuesta PW.
    /// </summary>
    public string PwResponseCode { get; set; }

    /// <summary>
    /// Codigo de error en la respuesta PW, si existe error al ejecutar la orden.
    /// </summary>
    public string PwResponseErrorCode { get; set; }

    /// <summary>
    /// Descripcion de error en la respuesta PW, si existe error al ejecutar la orden.
    /// </summary>
    public string PwResponseErrorDescription { get; set; }

    /// <summary>
    /// Clave foranea para tabla PWCustomerCard.
    /// </summary>
    public int PwCustomerCardId { get; set; }
    /// <summary>
    /// Indica si el pago preautorizado se confirmo
    /// </summary>
    public bool ConfirmDeferred { get; set; }

    /// <summary>
    /// Indica si el pago preautorizado se cancelo
    /// </summary>
    public bool CancelDeferred { get; set; }
}
