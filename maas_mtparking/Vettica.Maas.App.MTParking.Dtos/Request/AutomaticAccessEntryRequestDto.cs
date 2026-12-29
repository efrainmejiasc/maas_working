namespace Vettica.Maas.App.MTParking.Dtos.Request
{
    public class AutomaticAccessEntryRequestDto
    {
        // Identificador de la sesión de estacionamiento
        public string sessionId { get; set; }

        // Identificador de la ubicación de estacionamiento
        public string placeId { get; set; }

        // Marca de tiempo UTC cuando comenzó la actividad
        public DateTime actualStart { get; set; }

        // Tipo de credencial utilizada para identificar el vehículo
        public string credentialType { get; set; }

        // Valor de la credencial identificada
        public string localIdentifier { get; set; }
    }
}
