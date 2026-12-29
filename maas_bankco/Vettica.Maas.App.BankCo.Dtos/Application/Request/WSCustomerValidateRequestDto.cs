using System.ComponentModel.DataAnnotations;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request
{
    public class WSCustomerValidateRequestDto: BankCoWSCustomerValidateRequestDto
    {
        public string firmwareMobil { get; set; }

        [StringLength(30, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 30 caracteres.")]
        public string phoneNumber { get; set; }

        [StringLength(50, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 50 caracteres.")]
        public string firstName { get; set; }

        [StringLength(50, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 50 caracteres.")]
        public string firstSurname { get; set; }

        [StringLength(100, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 100 caracteres.")]
        public string emailNoPrivate { get; set; }
        public string birthDate { get; set; }
        public string ip { get; set; }

    }
}
