namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public  class BankCoFinancialInstitutionsResponseDto : CommonPropertyResponseDto
    {
        public MetaFinancialInstitutionsResponse meta { get; set; }

        public DataFinancialInstitutionsResponse data { get; set; }
    }

    public class MetaFinancialInstitutionsResponse
    {
        public string _messageId { get; set; }
        public DateTime _requestDateTime { get; set; }
        public string _applicationId { get; set; }
    }

    public class DataFinancialInstitutionsResponse
    {
        public List<FinancialInstitutionResponse> financialInstitutions { get; set; }
    }
    public class FinancialInstitutionResponse
    {
        public string financial_institution_code { get; set; }
        public string financial_institution_name { get; set; }
    }
}
