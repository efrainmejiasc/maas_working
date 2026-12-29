using System.Text.Json.Serialization;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    public class RetrieveCardClientResponseDto : CommonPropertyResponseDto
    {
        public List<PWCustomerCardResponse> data { get; set; }
    }

    public partial class PWCustomerCardResponse
    {
        /// <summary>
        /// Identificador único para cada registro de tarjeta.
        /// </summary>
        [JsonPropertyName("pwCustomerCardId")]
        public int PwCustomerCardId { get; set; }

        /// <summary>
        /// Fecha de creación del registro.
        /// </summary>
        [JsonPropertyName("createDate")]
        public DateTime CreateDate { get; set; }

        /// <summary>
        /// Franquicia asociada a la tarjeta en la tokenización en la respuesta de PW.
        /// </summary>
        [JsonPropertyName("pwResponseBrand")]
        public string PwResponseBrand { get; set; }

        /// <summary>
        /// Banco asociado a la tarjeta en la tokenización en la respuesta de PW.
        /// </summary>
        [JsonPropertyName("pwResponseBank")]
        public string PwResponseBank { get; set; }

        /// <summary>
        /// Últimos cuatro números de tarjeta MD5.
        /// </summary>
        [JsonPropertyName("cardLastFourNumber")]
        public string CardLastFourNumber { get; set; }

        /// <summary>
        /// Mes y año de expiración de la tarjeta.
        /// </summary>
        [JsonPropertyName("cardExpiration")]
        public string CardExpiration { get; set; }

        /// <summary>
        /// Código CVV de la tarjeta.
        /// </summary>
        [JsonPropertyName("cardCvv")]
        public string CardCvv { get; set; }

        /// <summary>
        /// Identificador UUID relacionado de la tarjeta.
        /// </summary>
        [JsonPropertyName("uuidPl")]
        public string UuidPl { get; set; }

        /// <summary>
        /// Tipo de tarjeta Debito/Credito.
        /// </summary>
        [JsonPropertyName("cardType")]
        public string CardType { get; set; }

        /// <summary>
        /// Tarjeta predeterminada para pagos si no e3sta asociada a ningun modulo.
        /// </summary>
        [JsonPropertyName("defaultCard")]
        public bool DefaultCard { get; set; }

        /// <summary>
        /// Identificador único autoincremental del módulo de pago.
        /// </summary>
        [JsonPropertyName("modulePaymentMethodCardId")]
        public int ModulePaymentMethodCardId { get; set; }

        /// <summary>
        /// Nombre único del módulo de negocio.
        /// </summary>
        [JsonPropertyName("moduleName")]
        public string ModuleName { get; set; }

        /// <summary>
        /// Identificador del registro de tarjeta del usuario en el módulo de pago.
        /// </summary>
        [JsonPropertyName("modulePaymentMethodUserCardId")]
        public int ModulePaymentMethodUserCardId { get; set; }

        /// <summary>
        /// Identificador cognito
        /// </summary>
        [JsonPropertyName("cognitoUserId")]
        public string CognitoUserId { get; set; }

        /// <summary>
        /// Indica si la tarjeta tiene transacciones pendientes.
        /// </summary>
        [JsonPropertyName("pendingPayment")]
        public bool PendingPayment { get; set; }

    }

}
