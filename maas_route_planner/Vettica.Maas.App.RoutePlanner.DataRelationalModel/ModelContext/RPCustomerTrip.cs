using System;
using System.Collections.Generic;

namespace Vettica.Maas.App.RoutePlanner.DataRelationalModel.ModelContext;

/// <summary>
/// Esta tabla almacena información sobre: Viajes del usuario.
/// </summary>
public partial class RPCustomerTrip
{
    /// <summary>
    /// Identificador autogenerado para cada registro.
    /// </summary>
    public int RPCustomerTripId { get; set; }

    /// <summary>
    /// Identificador del usuario.
    /// </summary>
    public string CognitoUserId { get; set; }

    /// <summary>
    /// Nombre del favorito.
    /// </summary>
    public string TripName { get; set; }

    /// <summary>
    /// Direccion del viaje.
    /// </summary>
    public string TripAddress { get; set; }

    /// <summary>
    /// Latitud del viaje.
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
}
