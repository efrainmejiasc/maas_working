using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class BlockUserRequestDto
    {
        ///api/User/UpsertBlockUser
        //PK_ID  USERMAASAPP
        public long UserId { get; set; }

        // Indican si se bloquea/desbloquea cada tipo
        public bool? AllBlocked { get; set; }
        public bool? ParkingBlocked { get; set; }
        public bool? CabifyBlocked { get; set; }

        // Motivo del cambio de estado
        public string? Reason { get; set; }

        // Medio de pago asociado al bloqueo (opcional)
        public string? PaymentMethod { get; set; }
    }
}
