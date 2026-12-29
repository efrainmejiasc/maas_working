using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class PaymentOperationRequestDto
    {
        /// <summary>
        /// Identificador único del usuario en Cognito (AWS)
        /// </summary>
        [Required]
        public string cognitoUserId { get; set; }

        /// <summary>
        /// Identificador de la tarjeta de pago en la tabla PWCustomerCard
        /// </summary>
        [Required]
        public int pwCustomerCardId { get; set; }

        /// <summary>
        /// Monto del debito a realizar
        /// </summary>
        [Required]
        public decimal amount { get; set; }

        /// <summary>
        /// Uso de la transaccion ['Recarga tarjeta tu llave', 'Pago de parqueadero']
        /// </summary>
        public string additionalData { get; set; }

        /// <summary>
        /// Identificador internno de la aplicacion Maas Base de MaasAppIdParent
        /// </summary>
        public string maasAppId { get; set; }

        /// <summary>
        /// Direccion IP del cliente
        /// </summary>
        [Required]
        public string ip { get; set; }

        /// <summary>
        /// Nombre del servicio proviene de la tabla ModulePaymentcard
        /// </summary>
        public string moduleName { get; set; }



        [JsonIgnore]
        public decimal amountDebit { get; set; }

        [JsonIgnore]
        public string currencyCode => "COP";

        [JsonIgnore]
        public string maasAppParentId { get; set; }
        [JsonIgnore]
        public string parentPwTransactionId { get; set; }
        [JsonIgnore]
        public string cvv { get; set; } = "123";
        [JsonIgnore]
        public string cardPan { get; set; } = "4018810000190011";
    }
}
