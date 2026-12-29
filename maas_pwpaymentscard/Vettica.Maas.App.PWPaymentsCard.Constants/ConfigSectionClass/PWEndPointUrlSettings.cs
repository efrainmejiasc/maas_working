namespace Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass
{
    public class PWEndPointUrlSettings
    {
        public string UrlBase { get; set; }
        public string CreatePerson { get; set; }
        public string DisableCard { get; set; }
        public string CreateTransaction { get; set; }
        public string TokenizeCustomerCard { get; set; }
        public string CreateOrderTcClient { get; set; }
        public string ExecuteOrderTcClient { get; set; }
        public string RetrievePersonByDocumentNumber { get; set; }
        public string ReverseTransaction { get; set; }
        public string RetrieveTransaction { get; set; }
        public string RetrieveAllTransactionStatuses { get; set; }

        public string SaveCardSecure { get; set; }
        public string CreateDeferredOrder { get; set; }
        public string ExecuteDeferredOrder { get; set; }
        public string ConfirmDeferredOrder { get; set; }
        public string CancelDeferredOrder { get; set; }
        public string BinCardType { get; set; }
    }
}
