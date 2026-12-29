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
    /// Objeto de Transferencia de Datos para solicitudes de ejecución de pago diferido.
    /// </summary>
    /// <remarks>
    /// Esta clase contiene los parámetros necesarios para ejecutar un pago diferido previamente creado
    /// a través del sistema de flujo de trabajo de pagos.
    /// </remarks>
    public class PWExecuteDeferredPaymentRequestAppDto
    {
        /// <summary>
        /// Identificador único del usuario del servicio de autenticación Cognito.
        /// </summary>
        /// <remarks>
        /// Este ID es proporcionado por AWS Cognito después de una autenticación exitosa del usuario.
        /// Se utiliza para validar la identidad del usuario durante la ejecución del pago.
        /// </remarks>
        [Required]
        public string cognitoUserId { get; set; }

        /// <summary>
        /// Identificador único de la orden de pago generada previamente.
        /// </summary>
        /// <remarks>
        /// UUID que referencia la orden de pago creada en la fase anterior del flujo.
        /// Debe corresponder a una orden válida y pendiente de ejecución.
        /// </remarks>
        [Required]
        public string order_uuid { get; set; }

        /// <summary>
        /// Referencia única de la transacción o identificador de negocio.
        /// </summary>
        /// <remarks>
        /// Código alfanumérico que identifica la transacción en el sistema del comercio.
        /// Utilizado para conciliación y seguimiento de la operación.
        /// </remarks>
        [Required]
        public string reference { get; set; }

        [JsonIgnore]
        public decimal amount { get; set; }

        /// <summary>
        /// Monto de la transacción a ejecutar.
        /// </summary>
        /// <remarks>
        /// El monto debe proporcionarse como una cadena que represente el valor numérico.
        /// Ejemplo: "150000" para ciento cincuenta mil COP.
        /// </remarks>
        [Required]
        public string amountDebit { get; set; }

        /// <summary>
        /// Indicador de confirmación para ejecutar el pago.
        /// </summary>
        /// <remarks>
        /// Valor booleano que confirma la intención de ejecutar el pago.
        /// True: Confirma y ejecuta el pago
        /// False: Cancela el pago 
        /// </remarks>
        [Required]
        public bool confirm { get; set; }
    }
}
