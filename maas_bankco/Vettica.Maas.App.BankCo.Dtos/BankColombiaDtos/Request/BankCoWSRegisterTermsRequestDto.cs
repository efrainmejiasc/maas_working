using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public class BankCoWSRegisterTermsRequestDto
    {
        public DataWSRegisterTermsRequest data { get; set; }
    }

    public class ClausesCustomerWSRegisterTermsRequest
    {
        [StringLength(6, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 6 caracteres.")]
        public string version { get; set; }
        public bool acceptance { get; set; }
        public string url { get; set; }
    }

    public class DataWSRegisterTermsRequest
    {
        public SecurityWSRegisterTermsRequest security { get; set; }
        public TermsConditionWSRegisterTermsRequest termsCondition { get; set; }
    }

    public class SecurityWSRegisterTermsRequest
    {
        [StringLength(1000, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 1000 caracteres.")]
        public string enrollmentKey { get; set; }
    }

    public class TermsConditionWSRegisterTermsRequest
    {
        public ClausesCustomerWSRegisterTermsRequest clausesCustomer { get; set; }
        public WalletTermsWSRegisterTermsRequest walletTerms { get; set; }
        public ThirdPartyWSRegisterTermsRequest thirdPartyClauses { get; set; }
    }

    public class WalletTermsWSRegisterTermsRequest
    {
        [StringLength(6, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 6 caracteres.")]
        public string version { get; set; }
        public bool acceptance { get; set; }
        public string url { get; set; }
    }

    public class ThirdPartyWSRegisterTermsRequest
    {
        public string acceptanceDate { get; set; }
    }

}
