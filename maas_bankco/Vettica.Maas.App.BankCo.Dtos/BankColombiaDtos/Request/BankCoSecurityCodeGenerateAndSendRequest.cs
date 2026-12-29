using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public partial class BankCoSecurityCodeGenerateAndSendRequest
    {
        /// <summary>
        /// Request body
        /// </summary>
        [Required]
        [JsonProperty("data")]
        public BankCoSecurityCodeGenerateAndSendRequestData Data { get; set; }
    }

    public partial class BankCoSecurityCodeGenerateAndSendRequestData
    {
        /// <summary>
        /// Datos del cliente
        /// </summary>
        [Required]
        [JsonProperty("customer")]
        public Customer Customer { get; set; }

        /// <summary>
        /// Si no es enviada se generara un uuid automaticamente y se enviara en la respuesta.
        /// </summary>
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }
    }

}
