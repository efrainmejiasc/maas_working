using System.ComponentModel.DataAnnotations;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public class BankCoAcceptTermsRequestDto
    {
        public DataAcceptTermsRequest data { get; set; }
    }

    public class DataAcceptTermsRequest
    {
        public CustomerAcceptTermsRequest customer { get; set; }
        public TermsConditionAcceptTermsRequest termsCondition { get; set; }
        public SecurityAcceptTermsRequest security { get; set; }
    }

    public class CustomerAcceptTermsRequest
    {
        public ContactDetailAcceptTermsRequest contactDetail { get; set; }
        public PersonalDataAcceptTermsRequest personalData { get; set; }
    }

    public class ContactDetailAcceptTermsRequest
    {
        [StringLength(250, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 250 caracteres.")]
        public string email { get; set; }

        [StringLength(30, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 30 caracteres.")]
        public string mobilePhoneNumber { get; set; }
    }

    public class PersonalDataAcceptTermsRequest
    {
        [StringLength(50, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 50 caracteres.")]
        public string firstName { get; set; }
        // public string secondName { get; set; }

        [StringLength(50, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 50 caracteres.")]
        public string firstSurname { get; set; }
        //public string secondSurname { get; set; }
        public string birthDate { get; set; }
        public bool politicallyExposedPerson { get; set; }
    }

    public class TermsConditionAcceptTermsRequest
    {
        public ProductTermsAcceptTermsRequest productTerms { get; set; }
        public ClausesCustomerAcceptTermsRequest clausesCustomer { get; set; }
        public WalletTermsAcceptTermsRequest walletTerms { get; set; }
        public ThirdPartyClausesTermsRequest thirdPartyClauses {  get; set; }
    }

    public class ProductTermsAcceptTermsRequest
    {
        [StringLength(3, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 3 caracteres.")]
        public string version { get; set; }
        public bool acceptance { get; set; }
    }

    public class ClausesCustomerAcceptTermsRequest
    {
        [StringLength(3, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 3 caracteres.")]
        public string version { get; set; }
        public bool acceptance { get; set; }
    }

    public class WalletTermsAcceptTermsRequest
    {
        [StringLength(3, MinimumLength = 1, ErrorMessage = "La longitud debe estar entre 1 y 3 caracteres.")]
        public string version { get; set; }
        public bool acceptance { get; set; }
    }

    public class SecurityAcceptTermsRequest
    {
        public string enrollmentKey { get; set; }
    }

    public class ThirdPartyClausesTermsRequest
    {
         public string acceptanceDate { get; set; }
    }

}
