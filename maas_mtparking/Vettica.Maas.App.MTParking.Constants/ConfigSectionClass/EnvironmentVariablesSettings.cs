namespace Vettica.Maas.App.MTParking.Constants.ConfigSectionClass
{
    public class EnvironmentVariablesSettings
    {
        public bool ExecuteTask { get; set; }
        public int TaskRestrictionPaymentInvoiceNumDays { get; set; }
        public string TaskCroneAccountingPaymentInvoice { get; set; }


        public string TaskCroneAutomaticAccesLockedCustomer { get; set; }
        public string TaskCroneAutomaticAccesUnlockedCustome { get; set; }
        
    }
}
