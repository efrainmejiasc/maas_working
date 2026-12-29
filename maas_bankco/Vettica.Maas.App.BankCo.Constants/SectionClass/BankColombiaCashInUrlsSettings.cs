using Vettica.Maas.App.BankCo.Constants.SectionClass.Base;

namespace Vettica.Maas.App.BankCo.Constants.SectionClass
{
    public  class BankColombiaCashInUrlsSettings : ApiSettings
    {
        public string UrlRetrieveTerms { get; set; }
        public string UrlPrepareTransaction {  get; set; }
        public string UrlRetrieveStatus { get; set; }
    }
}
