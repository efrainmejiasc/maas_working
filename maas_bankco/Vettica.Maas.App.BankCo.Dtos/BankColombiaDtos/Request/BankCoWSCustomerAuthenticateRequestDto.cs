using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public class BankCoWSCustomerAuthenticateRequestDto
    {
        public DataWSCustomerAuthenticateRequest data { get; set; }
    }

    public class DataWSCustomerAuthenticateRequest
    {
        public SecurityWSCustomerAuthenticateRequest security { get; set; }
    }
    public class SecurityWSCustomerAuthenticateRequest
    {
        [StringLength(1000, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 1000 caracteres.")]
        public string enrollmentKey { get; set; }

        [StringLength(10, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 10 caracteres.")]
        public string code { get; set; }
    }
}
