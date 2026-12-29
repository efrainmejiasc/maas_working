using System;
using System.Collections.Generic;

namespace Vettica.Maas.App.BankCo.Data.ModelsContext;

/// <summary>
/// Tabla de transacciones de CashIn
/// </summary>
public partial class BankcoCashIn
{
    /// <summary>
    /// Id Autogeneradob mñp
    /// </summary>
    public int IdCashIn { get; set; }

    /// <summary>
    /// Nombre completo del usuario
    /// </summary>
    public string FullName { get; set; }

    /// <summary>
    /// Identificador de la billetera
    /// </summary>
    public string RelationShipId { get; set; }

    /// <summary>
    /// Número de firmware móvil
    /// </summary>
    public string FirmwareMobile { get; set; }

    /// <summary>
    /// Telefono del usuario
    /// </summary>
    public string PhoneNumber { get; set; }

    /// <summary>
    /// Correo electronico del usuario
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Codigo de confirmacion de la transaccion
    /// </summary>
    public string ConfirmId { get; set; }

    /// <summary>
    /// Fecha de la transaccion
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Tipo de pago
    /// </summary>
    public string PaymentType { get; set; }

    /// <summary>
    /// Tipo de usuario
    /// </summary>
    public string PaymentUser { get; set; }

    /// <summary>
    /// Codigo de la institucion bancaria
    /// </summary>
    public string PaymentInstitutionCode { get; set; }

    /// <summary>
    /// Descripcion de la transaccion
    /// </summary>
    public string PaymentDescription { get; set; }

    /// <summary>
    /// Monto de la transaccion
    /// </summary>
    public double Amount { get; set; }

    /// <summary>
    /// Identificador de rastreo de la transaccion
    /// </summary>
    public string IdentifierRecordPrepared { get; set; }

    /// <summary>
    /// Estado de la transaccion
    /// </summary>
    public bool StatusTransaction { get; set; }

    /// <summary>
    /// Descripcion del estado de la transaccion
    /// </summary>
    public string StatusDescription { get; set; }

    /// <summary>
    /// Fecha de la transaccion retornado por bancolombia
    /// </summary>
    public DateTime DateTimeRecord { get; set; }
}
