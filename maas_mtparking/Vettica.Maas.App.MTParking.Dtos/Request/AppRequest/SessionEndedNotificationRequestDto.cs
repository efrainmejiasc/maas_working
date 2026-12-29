using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    public class SessionEndedNotificationRequestDto
    {
        /// <summary>
        /// Identificador de la sesión de estacionamiento.
        /// </summary>
        /// <remarks>
        /// Es un valor único de tipo UUID (Identificador Único Universal) que se utiliza para identificar 
        /// de manera única una sesión de estacionamiento específica. Este valor es obligatorio.
        /// </remarks>
        [Required]
        public string sessionId { get; set; }

        /// <summary>
        /// Identificador de la ubicación de estacionamiento.
        /// </summary>
        /// <remarks>
        /// Es un valor único de tipo UUID que se utiliza para identificar de manera única 
        /// una ubicación específica de estacionamiento. Este valor es obligatorio.
        /// </remarks>
        [Required]
        public string placeId { get; set; }

        /// <summary>
        /// Identificador de la cotización asociada a la sesión.
        /// </summary>
        public string quoteId { get; set; }

        /// <summary>
        /// Marca de tiempo UTC cuando comenzó la actividad.
        /// </summary>
        /// <remarks>
        /// Es un valor de tipo datetime que representa el momento exacto en que la actividad 
        /// de estacionamiento comenzó, en formato UTC (Tiempo Universal Coordinado). 
        /// Este valor es obligatorio.
        /// </remarks>
        [Required]
        public string actualStart { get; set; }

        /// <summary>
        /// Marca de tiempo UTC cuando terminó la actividad.
        /// </summary>
        /// <remarks>
        /// Es un valor de tipo datetime que representa el momento exacto en que la actividad 
        /// de estacionamiento terminó, en formato UTC. Este valor es obligatorio.
        /// </remarks>
        [Required]
        public string actualEnd { get; set; }

        /// <summary>
        /// Tipo de credencial utilizada para identificar el vehículo.
        /// </summary>
        /// <remarks>
        /// Es un valor enumerado que indica el tipo de credencial que se utilizó para identificar 
        /// el vehículo que accedió al estacionamiento. Los tipos pueden incluir, por ejemplo, RFID,
        /// matrícula del vehículo, u otros tipos definidos. Este valor es obligatorio.
        /// </remarks>
        [Required]
        public string credentialType { get; set; }

        /// <summary>
        /// Valor de la credencial identificada.
        /// </summary>
        /// <remarks>
        /// Es un valor de tipo cadena que contiene la información específica de la credencial 
        /// utilizada para identificar el vehículo, como el número de matrícula o el código RFID.
        /// Este valor es obligatorio.
        /// </remarks>
        [Required]
        public string localIdentifier { get; set; }

        /// <summary>
        /// Moneda del monto. Usa el estándar ISO-4217.
        /// </summary>
        /// <remarks>
        /// Es un valor de tipo cadena que indica la moneda en la que se expresa el monto pagado 
        /// o adeudado. Debe seguir el estándar ISO-4217 (por ejemplo, "USD" para dólares estadounidenses, 
        /// "EUR" para euros).
        /// </remarks>
        public string currency { get; set; }

        /// <summary>
        /// Monto pagado por la estancia.
        /// </summary>
        /// <remarks>
        /// Representa el monto que ya ha sido pagado por la estancia de estacionamiento. 
        /// Este valor es obligatorio.
        /// </remarks>
        [Required]
        public decimal amountPaid { get; set; }

        /// <summary>
        /// Monto adeudado por la estancia.
        /// </summary>
        /// <remarks>
        /// Representa el monto que aún debe ser pagado por la estancia de estacionamiento. 
        /// Este valor es obligatorio.
        /// </remarks>
        [Required]
        public decimal amountDue { get; set; }

        /// <summary>
        /// Indica si los impuestos están incluidos en los montos.
        /// </summary>
        public bool taxIncluded { get; set; }

        /// <summary>
        /// Indica si la salida del vehículo fue identificada o asumida.
        /// </summary>
        /// <remarks>
        /// Es un valor booleano que indica si la salida del vehículo fue identificada explícitamente (false) 
        /// o si se asumió por un proceso manual o automático (true).
        /// </remarks>
        public bool exitAssumed { get; set; }

        /// <summary>
        /// Estado del pago.
        /// </summary>
        /// <remarks>
        /// Es un valor enumerado que indica el estado actual del pago. Los estados pueden incluir 
        /// opciones como "paid" (pagado), "unpaid" (no pagado), "pending" (pendiente), etc.
        /// </remarks>
        public string paymentStatus { get; set; }

        /// <summary>
        /// Identificador del observador o sistema que reporta la finalización de la sesión.
        /// </summary>
        public string observerId { get; set; }
    }
}


