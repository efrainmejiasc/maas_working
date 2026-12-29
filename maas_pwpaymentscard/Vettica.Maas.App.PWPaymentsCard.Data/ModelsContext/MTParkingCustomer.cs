namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext
{
    public partial class MTParkingCustomer
    {
        /// <summary>
        /// Identificador autogenerado para cada registro.
        /// </summary>
        public int MTParkingCustomerId { get; set; }

        /// <summary>
        /// Nombre dl cliente.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Identificador MItte.
        /// </summary>
        public string CustomerId { get; set; }

        /// <summary>
        /// Identificador MaasApp.
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Identificador del Canal.
        /// </summary>
        public string ChannelId { get; set; }

        /// <summary>
        /// Identificador de cognito.
        /// </summary>
        public string CognitoUserId { get; set; }

        /// <summary>
        /// Numero identificacion.
        /// </summary>
        public string LocalIdentifier { get; set; }

        /// <summary>
        /// Tipo de identificacion
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Parquiaderos autoasignados
        /// </summary>
        public bool AutoAssign { get; set; }

        /// <summary>
        /// Cliente activo
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// Fecha y hora en que se creó el registro.
        /// </summary>
        public DateTime CreateDate { get; set; }
    }

}
