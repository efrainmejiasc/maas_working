using System.ComponentModel.DataAnnotations;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request
{
    public class AcceptTermsRequestDto: BankCoAcceptTermsRequestDto
    {
        public string firmwareMobil {  get; set; }

        [StringLength(250, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 250 caracteres.")]
        public string emailNoPrivate { get; set; }

        public string ip { get; set; }
    }
}
