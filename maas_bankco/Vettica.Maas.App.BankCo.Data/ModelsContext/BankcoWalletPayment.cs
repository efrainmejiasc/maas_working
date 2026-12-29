namespace Vettica.Maas.App.BankCo.Data.ModelsContext;

/// <summary>
/// Tabla de transacciones de pago
/// </summary>
public partial class BankcoWalletPayment
{
    /// <summary>
    /// Id Autogenerado
    /// </summary>
    public int IdWalletPayment { get; set; }

    /// <summary>
    /// Número de firmware móvil
    /// </summary>
    public string FirmwareMobile { get; set; }

    /// <summary>
    /// Fecha de la transaccion
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Fecha de cancelacion de la transaccion
    /// </summary>
    public DateTime CancelDate { get; set; }

    /// <summary>
    /// Estado de la transaccion
    /// </summary>
    public bool VoidedTransaction { get; set; }

    /// <summary>
    /// Identificador de la billetera
    /// </summary>
    public string RelationShipId { get; set; }

    /// <summary>
    /// Tipo de cuenta destino
    /// </summary>
    public string AccountTypeDestination { get; set; }

    /// <summary>
    /// Numero de Cuenta destino
    /// </summary>
    public string AccountNumberDestination { get; set; }

    /// <summary>
    /// Monto de la transaccion
    /// </summary>
    public double Amount { get; set; }

    /// <summary>
    /// Identificador de rastreo de la transaccion , MaasPay
    /// </summary>
    public string TrackingId { get; set; }

    /// <summary>
    /// Descripcion de la transaccion
    /// </summary>
    public string DescriptionTransaction { get; set; }

    /// <summary>
    /// Identificador de rastreo de la transaccion,Bancolombia
    /// </summary>
    public string MessageId { get; set; }

    /// <summary>
    /// Identificador de rastreo de la transaccion cancelada,Bancolombia
    /// </summary>
    public string MessageIdVoided { get; set; }

    /// <summary>
    /// Identificador de rastreo de la transaccion cancelada construido por MaasPay
    /// </summary>
    public string TrackingIdVoided { get; set; }

    /// <summary>
    /// Identificador de rastreo de la transaccion cancelada construido por MaasPay para Bancolombia
    /// </summary>
    public string TrackingIdBankco { get; set; }

    /// <summary>
    /// Codigo de respuestata HTTP
    /// </summary>
    public string CodeHttpResponse { get; set; }

    /// <summary>
    /// Mensaje de respuesta de la solicitud
    /// </summary>
    public string ResponseMessage { get; set; }
}
