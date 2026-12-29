using System;
using System.Collections.Generic;

namespace Vettica.Maas.App.RoutePlanner.DataRelationalModel.ModelContext;

/// <summary>
/// Esta tabla almacena información sobre: Lugares favoritos de usuario.
/// </summary>
public partial class RPCustomerFavoritePlace
{
    /// <summary>
    /// Identificador autogenerado para cada registro.
    /// </summary>
    public int RPCustomerFavoritePlaceId { get; set; }

    /// <summary>
    /// Identificador del usuario.
    /// </summary>
    public string CognitoUserId { get; set; }

    /// <summary>
    /// Nombre del favorito.
    /// </summary>
    public string PlaceName { get; set; }

    /// <summary>
    /// Direccion del favorito.
    /// </summary>
    public string PlaceAddress { get; set; }

    /// <summary>
    /// Latitud del lugar.
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// Longitud del lugar.
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// Fecha de creacion del registro.
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// Identificador de tercero que consume el servicio.
    /// </summary>
    public int RPClientId { get; set; }

    public virtual RPClient RPClient { get; set; }

    /// <summary>
    /// Ruta del imagen dentro del S3.
    /// </summary>
    public string? PlaceImagePath { get; set; }
}
