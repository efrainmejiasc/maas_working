using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    /// <summary>
    /// Representa la respuesta agrupada de tarjetas de cliente, 
    /// donde cada tarjeta incluye una lista de módulos asociados.
    /// Hereda las propiedades comunes de <see cref="CommonPropertyResponseDto"/>.
    /// </summary>
    public class RetrieveCardClientModuleResponseDto : CommonPropertyResponseDto
    {
        /// <summary>
        /// Lista de tarjetas del cliente, cada una con sus módulos asociados.
        /// </summary>
        public List<CustomerCardResponse> data { get; set; }

        /// <summary>
        /// Reglas de negocios con tarjetas 
        /// </summary>
        public CustomerCardBusinessResponse businessData { get; set; }
    }

    /// <summary>
    /// Representa una tarjeta del cliente (encabezado).
    /// Contiene la información principal de la tarjeta y los módulos relacionados.
    /// </summary>
    public class CustomerCardResponse
    {
        /// <summary>
        /// Identificador único de la tarjeta en el sistema.
        /// </summary>
        public int pwCustomerCardId { get; set; }

        /// <summary>
        /// Fecha y hora en que la tarjeta fue registrada.
        /// </summary>
        public DateTime createDate { get; set; }

        /// <summary>
        /// Marca de la tarjeta (ejemplo: VISA, MASTERCARD, AMEX).
        /// </summary>
        public string pwResponseBrand { get; set; }

        /// <summary>
        /// Banco emisor de la tarjeta.
        /// </summary>
        public string pwResponseBank { get; set; }

        /// <summary>
        /// Últimos cuatro dígitos visibles de la tarjeta.
        /// </summary>
        public string cardLastFourNumber { get; set; }

        /// <summary>
        /// Fecha de expiración de la tarjeta (ejemplo: "12/34").
        /// </summary>
        public string cardExpiration { get; set; }

        /// <summary>
        /// Tipo de tarjeta (ejemplo: Crédito, Débito).
        /// </summary>
        public string cardType { get; set; }

        /// <summary>
        /// Indica si esta tarjeta es la tarjeta predeterminada del cliente.
        /// </summary>
        public bool defaultCard { get; set; }

        /// <summary>
        /// Indica si esta tarjeta tiene una deuda pendiente.
        /// </summary>
        public bool pendingPayment { get; set; }

        /// <summary>
        /// Lista de módulos (servicios) asociados a esta tarjeta.
        /// </summary>
        public List<CustomerCardModuleResponse> modules { get; set; } = new List<CustomerCardModuleResponse>();
    }

    /// <summary>
    /// Representa la relación entre una tarjeta y un módulo (servicio) asociado.
    /// </summary>
    public class CustomerCardModuleResponse
    {
        /// <summary>
        /// Identificador del método de pago asociado a la tarjeta en el módulo.
        /// </summary>
        public int modulePaymentMethodCardId { get; set; }

        /// <summary>
        /// Nombre del módulo o servicio asociado (ejemplo: Parking, Cabify, TuLlave).
        /// </summary>
        public string moduleName { get; set; }

        /// <summary>
        /// Identificador del registro que relaciona al usuario con la tarjeta en el módulo.
        /// </summary>
        public int modulePaymentMethodUserCardId { get; set; }
    }

    public class CustomerCardBusinessResponse
    {
        /// <summary>
        /// Cantidad total de tarjetas (Crédito + Débito) que el usuario tiene vinculadas actualmente.
        /// </summary>
        public int totalCard { get; set; }

        /// <summary>
        /// Cantidad de tarjetas de Crédito que el usuario tiene vinculadas actualmente.
        /// </summary>
        public int totalCardTDC { get; set; }

        /// <summary>
        /// Cantidad de tarjetas de Débito que el usuario tiene vinculadas actualmente.
        /// </summary>
        public int totalCardTDD { get; set; }

        /// <summary>
        /// Límite máximo global de tarjetas permitidas  (Parametrizado en el Backend).
        /// </summary>
        public int numRestrictionTotalCard { get; set; }

        /// <summary>
        /// Límite máximo de tarjetas de Crédito permitidas (Parametrizado en el Backend).
        /// </summary>
        public int numRestrictionTotalTDC { get; set; }

        /// <summary>
        /// Límite máximo de tarjetas de Débito permitidas (Calculado dinámicamente como TotalCard - TotalTDC).
        /// </summary>
        public int numRestrictionTotalTDD { get; set; }

        /// <summary>
        /// Flag que indica si se debe activar la excepción de "Modo Comodín". 
        /// Es TRUE si el usuario tiene deudas, llegó al límite de TCs y tiene el permiso de excepción habilitado.
        /// </summary>
        public bool ruleAddCasePaymentPending { get; set; }
    }
}

