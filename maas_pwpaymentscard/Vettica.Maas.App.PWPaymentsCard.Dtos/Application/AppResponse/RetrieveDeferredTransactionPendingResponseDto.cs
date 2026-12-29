using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    public class RetrieveDeferredTransactionPendingResponseDto : CommonPropertyResponseDto
    {
        public List<RetrieveDeferredTransactionPendingResponse> data { get; set; }
    }

    public class RetrieveDeferredTransactionPendingResponse
    {
        /// <summary>
        /// Identificador único de la transacción diferida en la tabla PWDeferredTransaction
        /// </summary>
        public int pwDeferredTransactionId { get; set; }

        /// <summary>
        /// Identificador único del congelamiento de saldo
        /// </summary>
        public string maasAppId { get; set; }

        /// <summary>
        /// Identificador de la transacción diferida  padre  en la tabla PWDeferredTransaction
        /// </summary>
        public string? maasAppIdParent { get; set; }

        /// <summary>
        /// Nombre del módulo o servicio que generó la transacción
        /// Ejemplos: "Parking", "Cabify"
        /// </summary>
        public string moduleName { get; set; }

        /// <summary>
        /// Monto inicial autorizado para la transacción diferida
        /// Representa el importe original que fue pre-autorizado en la tarjeta del usuario
        /// </summary>
        public decimal deferredAmount { get; set; }

        /// <summary>
        /// Monto final que debe ser cobrado efectivamente
        /// </summary>
        public decimal deferredAmountFinal { get; set; }
    }
}
