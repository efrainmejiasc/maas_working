using System;
using System.Collections.Generic;

namespace Vettica.Maas.App.RoutePlanner.DataRelationalModel.ModelContext;

/// <summary>
/// Tabla maestro de identificación de clientes
/// </summary>
public partial class RPClient
{
    /// <summary>
    /// Ientificador autogenerado
    /// </summary>
    public int RPClientId { get; set; }

    /// <summary>
    /// Nombre del cliente
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Identificador único del cliente
    /// </summary>
    public string ClientId { get; set; }

    /// <summary>
    /// Contraseña secreta del cliente
    /// </summary>
    public string ClientSecret { get; set; }

    /// <summary>
    /// Estado de activación del cliente
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Fecha de creación del registro
    /// </summary>
    public DateTime CreateDate { get; set; }

    public virtual ICollection<RPCustomerFavoritePlace> RPCustomerFavoritePlaces { get; set; } = new List<RPCustomerFavoritePlace>();

    public virtual ICollection<RPCustomerTrip> RPCustomerTrips { get; set; } = new List<RPCustomerTrip>();
}
