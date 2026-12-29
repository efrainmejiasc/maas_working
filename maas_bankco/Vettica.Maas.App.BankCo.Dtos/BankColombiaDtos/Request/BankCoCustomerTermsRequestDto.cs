using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public  class BankCoCustomerTermsRequestDto
    {
        public DataCustomerTermsRequest data { get; set; }
    }

    public class CustomerTermsRequest
    {
        public IdentificationCustomerTermsRequest identification { get; set; }
    }

    public class DataCustomerTermsRequest
    {
        public CustomerTermsRequest customer { get; set; }
    }

    public class IdentificationCustomerTermsRequest
    {
        [StringLength(50, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 50 caracteres.")]
        public string type { get; set; }

        [StringLength(60, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 60 caracteres.")]
        public string number { get; set; }
        public string issuedDate { get; set; }
    }
}
