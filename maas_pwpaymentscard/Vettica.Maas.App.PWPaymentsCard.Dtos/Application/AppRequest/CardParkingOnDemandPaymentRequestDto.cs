using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class CardParkingOnDemandPaymentRequestDto
    {
        /// <summary>
        /// Identificador único del usuario en Cognito (servicio de autenticación de AWS).
        /// Este campo es obligatorio para asociar el pago con el usuario correspondiente.
        /// </summary>
        [Required]
        public string cognitoUserId { get; set; }

        /// <summary>
        /// Monto del pago a realizar por el estacionamiento.
        /// Debe ser enviado como string que representa el valor numérico.
        /// Este campo es obligatorio para procesar el pago.
        /// </summary>
        [Required]
        public string amount { get; set; }

        public string ip { get; set; }

        /// <summary>
        /// Identificador de orden externo (opcional).
        /// Puede ser usado para referenciar el pago con sistemas externos o para propósitos de tracking.
        /// </summary>
        public string external_order { get; set; }

        /// <summary>
        /// Identificador de orden del diferido.
        /// Puede ser usado para referenciar el pago con sistemas externos o para propósitos de tracking.
        /// </summary>
        public string maasAppIdDeferred { get; set; }
    }
}
