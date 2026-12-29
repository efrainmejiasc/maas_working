using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;


namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    /// <summary>
    /// Representa la respuesta para crear una nueva persona.
    /// </summary>
    public class CreatePersonResponseDto : CommonPropertyResponseDto
    {
        /// <summary>
        /// clase para crear una nueva persona.
        /// </summary>
        public CreatePersonResponseApp data { get; set; }
    }

    public class CreatePersonResponseApp
    {
        /// <summary>
        /// Nombre(s) de la persona registrada
        /// </summary>
        /// <example>Juan</example>
        public string firstname { get; set; }

        /// <summary>
        /// Apellido(s) de la persona registrada
        /// </summary>
        /// <example>Pérez</example>
        public string lastname { get; set; }

        /// <summary>
        /// Número de identificación de la persona
        /// </summary>
        /// <example>12345678</example>
        public string identification { get; set; }

        /// <summary>
        /// Correo electrónico registrado
        /// </summary>
        /// <example>juan.perez@example.com</example>
        public string email { get; set; }

        /// <summary>
        /// Teléfono de contacto
        /// </summary>
        /// <example>+5491145678901</example>
        public string phone { get; set; }

        /// <summary>
        /// Identificador único del registro en el sistema
        /// </summary>
        /// <example>507f1f77bcf86cd799439011</example>
        public string id { get; set; }

        /// <summary>
        /// Tipo de identificación asociado
        /// </summary>
        public CreatePersonIdidentificationtypeRespose ididentificationtype { get; set; }
    }
}


