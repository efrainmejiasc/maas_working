using System.Text.Json.Serialization;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response
{
    public class CommonPropertyResponseDto
    {
        /// <summary>
        /// Representa el estado general de la solicitud realizada.
        /// True indica que la operación fue exitosa, False indica que hubo un error.
        /// </summary>
        public bool statusRequest { get; set; }

        /// <summary>
        /// Código de estado HTTP de la respuesta.
        /// Ejemplos comunes: 200 (OK), 400 (Bad Request), 500 (Internal Server Error).
        /// </summary>
        public int httpCode { get; set; }

        /// <summary>
        /// Mensaje descriptivo asociado al código HTTP de respuesta.
        /// Proporciona información legible sobre el estado de la operación.
        /// </summary>
        public string httpMessage { get; set; }

        /// <summary>
        /// Información adicional o detallada sobre la respuesta.
        /// Puede contener detalles técnicos, mensajes de error extendidos o sugerencias.
        /// </summary>
        public string moreInformation { get; set; }

        /// <summary>
        /// Representación JSON del objeto de respuesta completo.
        /// Este campo es ignorado al serializar a JSON (no se incluye en la salida).
        /// Útil para propósitos de debugging o registro interno.
        /// </summary>
        [JsonIgnore]
        public string objJson { get; set; }
    }
}
