using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    /// <summary>
    /// Objeto de Transferencia de Datos para solicitudes de flujo de trabajo de pago diferido.
    /// </summary>
    /// <remarks>
    /// Esta clase contiene los parámetros necesarios para iniciar un proceso de pago diferido
    /// a través del sistema de flujo de trabajo de pagos.
    /// </remarks>
    public class PWCreateDeferredPaymentRequestAppDto
    {
        /// <summary>
        /// Identificador único del usuario del servicio de autenticación Cognito.
        /// </summary>
        /// <remarks>
        /// Este ID es proporcionado por AWS Cognito después de una autenticación exitosa del usuario.
        /// Se utiliza para identificar al usuario throughout el proceso de pago.
        /// </remarks>
        [Required]
        public string cognitoUserId { get; set; }

        /// <summary>
        /// Identificador único de la tarjeta de pago del cliente en el sistema.
        /// </summary>
        /// <remarks>
        /// Este ID referencia la tarjeta de pago específica almacenada en el perfil del cliente
        /// que será utilizada para la transacción de pago diferido.
        /// </remarks>
        [Required]
        public int pwCustomerCardId { get; set; }

        /// <summary>
        /// Dirección IP desde la que se origina la solicitud de pago.
        /// </summary>
        /// <remarks>
        /// Utilizada para validación de seguridad, detección de fraudes y propósitos de auditoría de transacciones.
        /// Debe ser una dirección IPv4 o IPv6 válida.
        /// </remarks>
        [Required]
        public string ip { get; set; }

        /// <summary>
        /// Monto de la transacción a procesar.
        /// </summary>
        /// <remarks>
        /// El monto debe proporcionarse como una cadena que represente el valor numérico.
        /// Ejemplo: "150000" para ciento cincuenta mil COP.
        /// </remarks>
        [Required]
        public string amount { get; set; }

        [JsonIgnore]
        public decimal amountDebit { get; set; }

        /// <summary>
        /// Datos adicionales requeridos para el procesamiento del pago.
        /// </summary>
        /// <remarks>
        /// Este campo typically contiene una cadena en formato JSON con información extendida
        /// como metadatos de transacción, detalles del cliente o parámetros personalizados necesarios
        /// para requisitos específicos de la pasarela de pago.
        /// </remarks>
        [Required]
        public string additionalData { get; set; }

        /// <summary>
        /// Código de moneda para la transacción.
        /// </summary>
        /// <remarks>
        /// Fijado en "COP" (Peso Colombiano) ya que este flujo de trabajo está diseñado específicamente
        /// para transacciones en moneda colombiana. Este campo se establece automáticamente
        /// y se ignora durante la serialización JSON.
        /// </remarks>
        [JsonIgnore]
        public string currencyCode => "COP";

        /// <summary>
        /// Nombre del servicio a que hace referencia el pago preautorixado.
        /// </summary>
        /// <remarks>
        /// TRANSMIPASS, PARKING, CABIFY
        /// </remarks>
        [Required]
        public string moduleName { get; set; }

        [JsonIgnore]
        public string cvv => "123";
        [JsonIgnore]
        public string cardPan => "4018810000190011";
    }
}
