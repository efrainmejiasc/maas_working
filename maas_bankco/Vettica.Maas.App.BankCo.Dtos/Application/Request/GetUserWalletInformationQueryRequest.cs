using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.BankCo.Dtos.Application.Request
{
    public class GetUserWalletInformationQueryRequest
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Firmware { get; set; }
    }
}