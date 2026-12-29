using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public class BankCoWSWalletListProductRequestDto
    {
        public DataWSWalletListProductRequest data { get; set; }
    }
    public class DataWSWalletListProductRequest
    {
        public SecurityWSWalletListProductRequest security { get; set; }
    }
    public class SecurityWSWalletListProductRequest
    {
        [StringLength(1000, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 1000 caracteres.")]
        public string enrollmentKey { get; set; }
    }
}
