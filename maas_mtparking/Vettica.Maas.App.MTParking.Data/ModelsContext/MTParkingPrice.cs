using System;
using System.Collections.Generic;

namespace Vettica.Maas.App.MTParking.Data.ModelsContext;

/// <summary>
/// Tabla que almacena los precios promedio de parqueaderos por ciudad y aliado.
/// </summary>
public partial class MTParkingPrice
{
    /// <summary>
    /// Identificador único del registro de precio de parqueadero.
    /// </summary>
    public int MTParkingPriceId { get; set; }

    /// <summary>
    /// Identificador del parqueadero. Puede ser NULL cuando no aplica o no se tiene referencia externa.
    /// </summary>
    public string PlaceId { get; set; }

    /// <summary>
    /// Nombre del parqueadero o establecimiento.
    /// </summary>
    public string PlaceName { get; set; }

    /// <summary>
    /// Costo promedio del parqueadero con IVA incluido.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Ciudad donde se encuentra el parqueadero.
    /// </summary>
    public string City { get; set; }

    /// <summary>
    /// Fecha y hora de creación del registro. Se asigna automáticamente al momento de la inserción.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Nombre del aliado que provee la información del precio (ej. INCOMELEC).
    /// </summary>
    public string Ally { get; set; }

    /// <summary>
    /// Activo o inactivo dentro del sistaema.
    /// </summary>
    public bool Enabled { get; set; }
}
