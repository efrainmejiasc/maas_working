using System;
using System.Collections.Generic;

namespace Vettica.Maas.App.MTParking.Data.ModelsContext;

public partial class BlockUsers
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public bool AllBlocked { get; set; }

    public bool ParkingBlocked { get; set; }

    public bool CabifyBlocked { get; set; }

    public DateTime DateCreate { get; set; }

    public DateTime? DateUpdate { get; set; }
}
