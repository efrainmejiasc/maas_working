using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public class BankCoWSEnrollmentRegisterRequestDto
    {
        public DataWSEnrollmentRegisterRequest data { get; set; }
    }

    public class AccountsWSEnrollmentRegisterRequest
    {
        public string type { get; set; }
        public string numberEncoded { get; set; }
    }

    public class DataWSEnrollmentRegisterRequest
    {
        public AccountsWSEnrollmentRegisterRequest accounts { get; set; }
        public SecurityWSEnrollmentRegisterRequest security { get; set; }
    }

    public class SecurityWSEnrollmentRegisterRequest
    {
        [StringLength(1000, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 1000 caracteres.")]
        public string enrollmentKey { get; set; }
    }

}
