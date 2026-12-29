using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public class BankCoWSCustomerValidateRequestDto
    {
        public DataWSCustomerValidateRequest data { get; set; }
    }

    public class CustomerWSRequest
    {
        public IdentificationWSCustomerValidateRequest identification { get; set; }
    }

    public class DataWSCustomerValidateRequest
    {
        public CustomerWSRequest customer { get; set; }
    }

    public class IdentificationWSCustomerValidateRequest
    {
        [StringLength(50, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 50 caracteres.")]
        public string type { get; set; }

        [StringLength(60, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 60 caracteres.")]
        public string number { get; set; }

        public string issuedDate { get; set; }
    }

  
}
