using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public class BankCoWalletInformationRequestDto
    {
        public DataWalletInformationRequest data { get; set; }
    }
    public class CustomerWalletInformationRequest
    { 
        public Relationship relationship { get; set; }
    }

    public class DataWalletInformationRequest
    {
        public CustomerWalletInformationRequest customer { get; set; }
    }

    public class Relationship
    {
        [StringLength(60, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 60 caracteres.")]
        public string number { get; set; }
    }

}
