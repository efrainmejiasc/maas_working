using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    /// <summary>
    /// Respuesta estándar para los pagos diferidos del flujo de trabajo.
    /// Contiene información de resultado y los datos específicos de la transacción de pago diferido.
    /// </summary>
    public class DeferredWorkFlowPaymentResponseDto : CommonPropertyResponseDto
    {
        /// <summary>
        /// Datos específicos de la respuesta al pago diferido.
        /// </summary>
        public DeferredWorkFlowPaymentResponse data { get; set; }
    }

    /// <summary>
    /// Representa la información principal del resultado de un pago diferido,
    /// incluyendo el monto debitado y el listado de transacciones relacionadas.
    /// </summary>
    public class DeferredWorkFlowPaymentResponse
    {
        /// <summary>
        /// Monto original del pago diferido.
        /// </summary>
        public decimal originalAmount { get; set; }

        /// <summary>
        /// Monto total debitado en la operación de pago diferido.
        /// </summary>
        public decimal debitAmount { get; set; }

        /// <summary>
        /// Lista de detalles de las transacciones realizadas durante el proceso.
        /// </summary>
        public List<TransactionDetail> transactions { get; set; } = new List<TransactionDetail>();

        /// <summary>
        /// Propiedad resumen  de detalles de los STATUS de las transacciones.
        /// </summary>
        public DeferredTransactionResponse deferredTransaction { get; set; } = new DeferredTransactionResponse();
    }

    /// <summary>
    /// Detalle de cada transacción individual asociada al pago diferido.
    /// Incluye identificadores, montos, estado y fecha de la transacción.
    /// </summary>
    public class TransactionDetail
    {
        /// <summary>
        /// Identificador único de la transacción.
        /// </summary>
        public string transactionId { get; set; }

        /// <summary>
        /// Identificador único de la ordenn.
        /// </summary>
        public string orderUuid { get; set; }

        /// <summary>
        /// Identificador de la aplicación en MAAS asociada a la transacción.
        /// </summary>
        public string maasAppId { get; set; }

        /// <summary>
        /// Monto de dinero procesado en la transacción.
        /// </summary>
        public decimal amount { get; set; }

        /// <summary>
        /// Estado actual de la transacción (ejemplo: SUCCESS, FAILED, PENDING).
        /// </summary>
        public string transactionStatus { get; set; }

        /// <summary>
        /// Fecha y hora en que se realizó la transacción.
        /// </summary>
        public DateTime transactionDate { get; set; }

        /// <summary>
        /// Referencia única de la transacción para reconciliación.
        /// </summary>
        public string reference { get; set; }

        /// <summary>
        /// Moneda de la transacción (ISO 4217).
        /// </summary>
        public string currency { get; set; } = "COP";

        /// <summary>
        /// Método de pago utilizado.
        /// </summary>
        public string paymentMethod { get; set; }

        /// <summary>
        /// Código de error en caso de transacción fallida.
        /// </summary>
        public string errorCode { get; set; }

        /// <summary>
        /// Mensaje descriptivo del resultado de la transacción.
        /// </summary>
        public string message { get; set; }
    }

    public class DeferredTransactionResponse
    {
        /// <summary>
        /// Representa la respuesta de una transacción diferida en el sistema de pagos.
        /// Contiene información detallada sobre el STATUS y los montos de una transacción diferida.
        /// </summary>
        public List<PWDeferredTransactionResponse> deferredTransactions { get; set; }
    }


    public class PWDeferredTransactionResponse
    {
        /// <summary>
        /// Identificador único de la transacción diferida en el sistema.
        /// </summary>
        public int PwDeferredTransactionId { get; set; }

        /// <summary>
        /// Identificador del usuario en Amazon Cognito asociado a la transacción.
        /// </summary>
        public string CognitoUserId { get; set; }

        /// <summary>
        /// Identificador único de la aplicación MaaS (Mobility-as-a-Service) que originó la transacción.
        /// </summary>
        public string MaasAppId { get; set; }

        /// <summary>
        /// Identificador de la aplicación MaaS padre, si esta transacción es derivada de otra.
        /// Puede ser nulo si es la transacción principal.
        /// </summary>
        public string? MaasAppIdParent { get; set; }

        /// <summary>
        /// Monto original diferido de la transacción.
        /// </summary>
        public decimal DeferredAmount { get; set; }

        /// <summary>
        /// Monto final diferido después de ajustes o procesamiento.
        /// Puede diferir del monto original debido a comisiones o ajustes.
        /// </summary>
        public decimal? DeferredAmountFinal { get; set; }

        /// <summary>
        /// Diferencia entre el monto original y el monto final diferido.
        /// Valor positivo indica incremento, negativo indica decremento.
        /// </summary>
        public decimal? DeferredAmountDifference { get; set; }

        /// <summary>
        /// Monto que ha sido debitado efectivamente de la cuenta del usuario.
        /// </summary>
        public decimal? DeferredAmountDebit { get; set; }

        /// <summary>
        /// Estado actual de la transacción (ej: "Pending", "Confirmed", "Cancelled", "Completed").
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Indica si el estado de la transacción es considerado exitoso o válido.
        /// </summary>
        public bool StatusOK { get; set; }

        /// <summary>
        /// Indica si la transacción ha sido confirmada por el usuario o el sistema.
        /// </summary>
        public bool Confirm { get; set; }

        /// <summary>
        /// Indica si la transacción ha sido cancelada por el usuario o el sistema.
        /// </summary>
        public bool Cancel { get; set; }

        /// <summary>
        /// Fecha y hora en que se creó la transacción diferida.
        /// </summary>
        public DateTime CreateDate { get; set; }

        /// <summary>
        /// Fecha y hora en que la transacción fue confirmada, si aplica.
        /// Nulo si la transacción aún no ha sido confirmada.
        /// </summary>
        public DateTime? ConfirmationDate { get; set; }

        /// <summary>
        /// Identificador de la tarjeta del cliente utilizada para la transacción.
        /// </summary>
        public int PwCustomerCardId { get; set; }

        /// <summary>
        /// Nombre del módulo o servicio que procesó la transacción.
        /// </summary>
        public string ModuleName { get; set; }

        /// <summary>
        /// Identificador de la transacción proporcionado por el sistema de pagos.
        /// </summary>
        public string PwResponseTransactionId { get; set; }

        /// <summary>
        /// Identificador de la transacción padre, si esta transacción es derivada de otra.
        /// Utilizado para tracking y relaciones entre transacciones.
        /// </summary>
        public string ParentPwTransactionId { get; set; }
    }
}


