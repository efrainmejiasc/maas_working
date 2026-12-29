using Vettica.Maas.App.BankCo.Constants.SectionClass.Base;

namespace Vettica.Maas.App.BankCo.Constants.SectionClass
{
    public class BankColombiaWalletPaymentsUrlsSettings: ApiSettings
    {
        public string UrlTransfersBetweenAccounts { get; set; }
        public string UrlAccountsTransfersVoid { get; set; }
    }
}
