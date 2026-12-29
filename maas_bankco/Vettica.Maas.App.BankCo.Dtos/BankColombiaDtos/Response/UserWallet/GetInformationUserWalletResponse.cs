using Newtonsoft.Json;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response.UserWallet
{
    public class GetInformationUserWalletResponse
    {
        /// <summary>
        /// Id de relacion BALM-MaasPay
        /// </summary>
        [JsonProperty("data")]
        public GetInformationUserWalletResponseData Data { get; set; }
    }
    public class GetInformationUserWalletResponseData
    {
        /// <summary>
        /// Id de relacion BALM-MaasPay
        /// </summary>
        public string RelationShipId { get; set; }
        /// <summary>
        /// Primer nombre
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Primer apellido
        /// </summary>
        public string SurName { get; set; }

        /// <summary>
        /// Numero de telefono
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Numero de cuenta bancolombia enmascarada
        /// </summary>
        public string MaskedAccountBankCoPay { get; set; }

        /// <summary>
        /// Tiene clave pin registrada? 
        /// </summary>
        public bool HasPinPassword { get; set; }

        /// <summary>
        /// Usuario bloqueado
        /// </summary>

        public bool UserLocked { get; set; }

        /// <summary>
        /// Fecha fin de bloqueo de usuario
        /// </summary>
        public DateTime? UserLockEndDate { get; set; }


        /// <summary>
        /// Numero de documento
        /// </summary>
        public string DocumentNumber { get; set; }
    }
}