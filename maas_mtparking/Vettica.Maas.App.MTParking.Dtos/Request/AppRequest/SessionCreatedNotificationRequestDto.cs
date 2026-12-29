using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    public class SessionCreatedNotificationRequestDto
    {

        /// <summary>
        /// Identificador de la sesión de estacionamiento.
        /// </summary>
        /// <remarks>
        /// Es un valor único de tipo UUID (Identificador Único Universal) que se utiliza 
        /// para identificar de manera única una sesión de estacionamiento específica.
        /// Este valor es obligatorio.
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
        /// Nombre del estacionamiento.
        /// </summary>
        /// <remarks>
        /// Es un valor de tipo cadena 
        /// Nombre del  específico de estacionamiento. Este valor es opcional.
        /// </remarks>
        public string placeName { get; set; }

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
        /// Monto para la transaccion preautorizada.
        /// </summary>
        public decimal?  amount { get; set; }

        /// <summary>
        /// Identificador del pago interno para auditoria.
        /// </summary>
        [JsonIgnore]
        public string MaasAppId { get; set; }

    }
}


