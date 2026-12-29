using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public class BankCoValidateOtpRequestDto
    {
        public DataValidateCodeRequest data { get; set; }
    }
    public class DataValidateCodeRequest
    {
        public SecurityValidateCodeRequest security { get; set; }

        [StringLength(20, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 20 caracteres.")]
        public string securityCode { get; set; }
    }

    public class SecurityValidateCodeRequest
    {
        [StringLength(1000, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 1000 caracteres.")]
        public string enrollmentKey { get; set; }
    }
}
