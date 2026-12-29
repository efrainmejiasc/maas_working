using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request
{
    public class PostPinPasswordBankCoUserWalletRequest
    {
        [Required(ErrorMessage = "El campo PinPassword es requerido.")]
        [RegularExpression("^[0-9]{4}$", ErrorMessage = "El PinPassword debe ser un numero de 4 dígitos.")]
        public string PinPassword { get; set; }
    }
}
