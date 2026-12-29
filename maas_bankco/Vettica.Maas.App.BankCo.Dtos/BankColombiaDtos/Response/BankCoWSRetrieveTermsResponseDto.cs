namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoWSRetrieveTermsResponseDto:CommonPropertyResponseDto
    {
        public DataWSRetrieveTermsResponse data { get; set; }
    }

    public class ClausesCustomerWSRetrieveTermsResponse
    {
        public string version { get; set; }
        public string url { get; set; }
    }

    public class DataWSRetrieveTermsResponse
    {
        public TermsConditionWSRetrieveTermsResponse termsCondition { get; set; }
    }

    public class TermsConditionWSRetrieveTermsResponse
    {
        public ClausesCustomerWSRetrieveTermsResponse clausesCustomer { get; set; }
        public WalletTermsWSRetrieveTermsResponse walletTerms { get; set; }
    }

    public class WalletTermsWSRetrieveTermsResponse
    {
        public string version { get; set; }
        public string url { get; set; }
    }
}
