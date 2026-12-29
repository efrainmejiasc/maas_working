using System.ComponentModel.DataAnnotations;


namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    /// <summary>
    /// DTO para la creación de una nueva persona en el sistema
    /// </summary>
    public class CreatePersonRequestDto
    {
        /// <summary>
        /// Identificador único del usuario en Cognito (AWS)
        /// </summary>
        [Required]
        public string cognitoUserId { get; set; }

        /// <summary>
        /// Nombre(s) de la persona
        /// </summary>
        [Required]
        public string firstname { get; set; }

        /// <summary>
        /// Apellido(s) de la persona
        /// </summary>
        [Required]
        public string lastname { get; set; }

        /// <summary>
        /// Tipo de identificación (ej. DNI, Pasaporte, Licencia, etc.)
        /// </summary>
        [Required]
        public string ididentificationtype { get; set; }

        /// <summary>
        /// Número de identificación correspondiente al tipo especificado
        /// </summary>
        [Required]
        public string identification { get; set; }

        /// <summary>
        /// Correo electrónico de contacto de la persona
        /// </summary>
        [Required]
        public string email { get; set; }

        /// <summary>
        /// Número de teléfono de contacto de la persona
        /// </summary>
        [Required]
        public string phone { get; set; }

        /// <summary>
        /// Estado o provincia de residencia de la persona (opcional)
        /// </summary>
        public string state { get; set; }

        /// <summary>
        /// Ciudad de residencia de la persona (opcional)
        /// </summary>
        public string city { get; set; }

        /// <summary>
        /// Dirección física de residencia de la persona (opcional)
        /// </summary>
        public string address { get; set; }

        /// <summary>
        /// Código postal de la dirección de residencia (opcional) (opcional)
        /// </summary>
        public string zipcode { get; set; }

    }
}
