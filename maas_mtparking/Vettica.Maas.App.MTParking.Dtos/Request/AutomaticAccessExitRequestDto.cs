namespace Vettica.Maas.App.MTParking.Dtos.Request
{
    public class AutomaticAccessExitRequestDto
    {

        // Identificador de la sesión de estacionamiento
        public string sessionId { get; set; }

        // Identificador de la ubicación de estacionamiento
        public string placeId { get; set; }

        // Marca de tiempo UTC cuando comenzó la actividad
        public DateTime actualStart { get; set; }

        // Marca de tiempo UTC cuando terminó la actividad
        public DateTime actualEnd { get; set; }

        // Tipo de credencial utilizada para identificar el vehículo
        public string credentialType { get; set; }

        // Valor de la credencial identificada
        public string localIdentifier { get; set; }

        // Moneda del monto. Utiliza el estándar ISO-4217.
        public string currency { get; set; }

        // Valor del monto de la estancia de estacionamiento
        public float stayAmount { get; set; }

        // Falso si el vehículo se identifica al salir, verdadero si se asume por un proceso manual o automático
        public bool assumedExit { get; set; }
    }
}
