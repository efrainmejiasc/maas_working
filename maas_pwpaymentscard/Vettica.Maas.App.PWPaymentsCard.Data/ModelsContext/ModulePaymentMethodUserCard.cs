namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

/// <summary>
/// Tabla de relación entre usuarios, sus tarjetas y los módulos de pago disponibles
/// </summary>
public partial class ModulePaymentMethodUserCard
{
    /// <summary>
    /// Identificador único autoincremental de la relación
    /// </summary>
    public int ModulePaymentMethodUserCardId { get; set; }

    /// <summary>
    /// Referencia a la tarjeta del usuario en la tabla PWCustomerCard
    /// </summary>
    public int PwCustomerCardId { get; set; }

    /// <summary>
    /// Referencia al módulo de pago en la tabla ModulePaymentMethodCard
    /// </summary>
    public int ModulePaymentMethodCardId { get; set; }

    /// <summary>
    /// Identificador del usuario en Cognito (AWS)
    /// </summary>
    public string CognitoUserId { get; set; }

    /// <summary>
    /// Indica si esta relación tarjeta-módulo está activa para el usuario
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Fecha y hora de creación de esta relación
    /// </summary>
    public DateTime? CreateDate { get; set; }

    public virtual ModulePaymentMethodCard ModulePaymentMethod { get; set; }
}
