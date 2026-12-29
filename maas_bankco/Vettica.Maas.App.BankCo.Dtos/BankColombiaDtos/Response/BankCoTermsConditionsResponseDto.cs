namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoTermsConditionsResponseDto : CommonPropertyResponseDto
    {
        public SecurityTermsConditionsResponse security { get; set; }
        public DataTermsConditionsResponse data { get; set; }
        public Meta  meta { get; set; }
    }

    public class ClausesCustomerTermsConditionsResponse
    {
        public string version { get; set; }
        public string url { get; set; }
    }

    public class DataTermsConditionsResponse
    {
        public TermsCondition termsCondition { get; set; }
    }

    public class Meta 
    {
        public DateTime _requestDateTime { get; set; }
        public string _applicationId { get; set; }
        public string _messageId { get; set; }
    }

    public class ProductTermsTermsConditionsResponse
    {
        public string version { get; set; }
        public string url { get; set; }
    }
    public class SecurityTermsConditionsResponse
    {
        public string enrollmentKey { get; set; }
    }

    public class TermsCondition
    {
        public ClausesCustomerTermsConditionsResponse clausesCustomer { get; set; }
        public WalletTermsTermsConditionsResponse walletTerms { get; set; }
        public ProductTermsTermsConditionsResponse productTerms { get; set; }
    }

    public class WalletTermsTermsConditionsResponse
    {
        public string version { get; set; }
        public string url { get; set; }
    }

}
