namespace Vettica.Maas.App.MTParking.Dtos.Response
{
    public class RetrieveIdentifierCustomerResponseDto : CommonPropertyResponseDto
    {
        public List<MTParkingCustomerResponse> data { get; set; }
    }

    /// <summary>
    /// Esta tabla almacena información sobre clientes creados en Mitte.
    /// </summary>
    public partial class MTParkingCustomerResponse
    {
        /// <summary>
        /// Nombre dl cliente.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Apellido del cliente.
        /// </summary>
        public string SurName { get; set; }

        /// <summary>
        /// Identificador MaasApp.
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Tipo de identificacion
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Numero identificacion.
        /// </summary>
        public string LocalIdentifier { get; set; }

        /// <summary>
        /// Numero de identificacion.
        /// </summary>
        public string IdentificationNumber { get; set; }

        /// <summary>
        /// Tipo de identificacion.
        /// </summary>
        public string IdentificationType { get; set; }

        /// <summary>
        /// Correo electronico.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Correo electronico.
        /// </summary>
        public string PhoneNumber { get; set; }
    }

}
