using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public class BankCoCreateProductRequestDto
    {
        public DataCreateProductRequest data { get; set; }
    }

    public class DataCreateProductRequest
    {
        public SecurityCreateProductRequest security { get; set; }

        [StringLength(20, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 20 caracteres.")]
        public string securityCode { get; set; }
    }

    public class SecurityCreateProductRequest
    {
        [StringLength(1000, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 1000 caracteres.")]
        public string enrollmentKey { get; set; }
    }
}
