using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    public class RecoveryRequestClientResponseDto : CommonPropertyResponseDto
    {
        public List<RecoveryRequestClientResponse> data { get; set; }
    }

    public class RecoveryRequestClientResponse
    {
        public int pwDeferredTransactionIdRequest { get; set; }
        public string maasAppIdRequest { get; set; }
        public string? maasAppIdParentRequest { get; set; }
        public decimal amountDebit { get; set; }
        public List<TransactionsDetailsResponse> details { get; set; }

    }
    public class TransactionsDetailsResponse
    {
        /// <summary>
        /// Id tabla PWDeferredTransactiom.
        /// </summary>
        public int pwDeferredTransactionId { get; set; }

        /// <summary>
        /// Identificador base - interno de la transaccion .
        /// </summary>
        public string maasAppId { get; set; }

        /// <summary>
        /// Identificador derivado - interno de la transaccion .
        /// </summary>
        public string? maasAppIdParent { get; set; }

        /// <summary>
        /// Identificador único - base de la transacción en la api de Paymentsway.
        /// </summary>
        public string pwResponseTransactionId { get; set; }

        /// <summary>
        /// Identificador único - derivado de la transacción en la api de Paymentsway.
        /// </summary>
        public string parentPwTransactionId { get; set; }
        /// <summary>
        /// Identificador único de la ordenn.
        /// </summary>
        public string order_uuid { get; set; }

        /// <summary>
        /// Monto original diferido de la transacción.
        /// </summary>
        public decimal deferredAmount { get; set; }

        /// <summary>
        /// Monto final diferido después de ajustes o procesamiento.
        /// Puede diferir del monto original debido a comisiones o ajustes.
        /// </summary>
        public decimal? deferredAmountFinal { get; set; }

        /// <summary>
        /// Monto que ha sido debitado efectivamente de la cuenta del usuario.
        /// </summary>
        public decimal? deferredAmountDebit { get; set; }

        /// <summary>
        /// Indica si la transacción ha sido confirmada por el usuario o el sistema.
        /// </summary>
        public bool confirm { get; set; }

        /// <summary>
        /// Indica si la transacción ha sido cancelada por el usuario o el sistema.
        /// </summary>
        public bool cancel { get; set; }

        /// <summary>
        /// Fecha y hora en que se realizó la transacción.
        /// </summary>
        public DateTime createDate { get; set; }

        /// <summary>
        /// Fecha y hora en que se confirma o cancela la transaccion.
        /// </summary>
        public DateTime confirmationDate { get; set; }

        /// <summary>
        /// Estado actual de la transacción (ejemplo: CONFIRMED, CANCELED).
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// Producto o servicio de la transaccion.
        /// </summary>
        public string moduleName { get; set; }

        /// <summary>
        /// Codigo de respuesta.
        /// </summary>
        public int code { get; set; }

        /// <summary>
        /// Mensaje de respuesta.
        /// </summary>
        public string? message { get; set; }

        /// <summary>
        /// id de la tarjeta.
        /// </summary>
        public int pwCustomerCardId { get; set; }
    }
}
