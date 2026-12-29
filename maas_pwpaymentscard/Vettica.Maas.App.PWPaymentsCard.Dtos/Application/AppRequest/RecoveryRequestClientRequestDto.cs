using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class RecoveryRequestClientRequestDto
    {
        public List<RecoveryRequestClientRequest> data { get; set; }
    }

    public class RecoveryRequestClientRequest
    {
        /// <summary>
        /// Identificador de la transaccion en la tabla PWDeferredTransaction
        /// </summary>
        public int pwDeferredTransactionId { get; set; }
    }
}
