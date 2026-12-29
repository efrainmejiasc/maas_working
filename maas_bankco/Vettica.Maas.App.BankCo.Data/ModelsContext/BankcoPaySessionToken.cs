namespace Vettica.Maas.App.BankCo.Data.ModelsContext;

/// <summary>
/// Tabla maestro para tokens BALM segun ambito
/// </summary>
public partial class BankcoPaySessionToken
{
    /// <summary>
    /// Codgo primario MaasPay
    /// </summary>
    public string CodeId { get; set; }

    /// <summary>
    /// Producto Api Bancolombia
    /// </summary>
    public string Product { get; set; }

    /// <summary>
    /// Ambito Api Bancolombia
    /// </summary>
    public string Scope { get; set; }

    /// <summary>
    /// Token segun ambito
    /// </summary>
    public string Token { get; set; }

    /// <summary>
    /// Fecha de creacion del registro
    /// </summary>
    public DateTime CreateDate { get; set; }
}