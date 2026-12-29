namespace Vettica.Maas.App.PWPaymentsCard.Data.Models
{
    public class DeferredUnifiedPaymentPendingModel
    {
        // Campos clave para reconciliación
        public string Service_MaasAppIdInner { get; set; }
        public string CognitoUserId { get; set; }
        public decimal Service_Amount { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime Service_CreateDate { get; set; }

        // Campos específicos de PW
        public string MaasAppId { get; set; }
        public string? MaasAppIdParent { get; set; }
        public int? PwDeferredTransactionId { get; set; }
        public string PwResponseTransactionId { get; set; }
        public string ParentPwTransactionId { get; set; }
        public string ModuleName { get; set; }
        public decimal DeferredAmount { get; set; }
        public decimal? DeferredAmountFinal { get; set; }
        public decimal? DeferredAmountDifference { get; set; }
        public decimal? DeferredAmountDebit { get; set; }
        public bool StatusOK { get; set; }
        public string Status { get; set; }

        // Campos específicos de MT
        public int? MTParkingEndedSessionId { get; set; }
        public string SessionId { get; set; }

        public ReconciliationStatus ReconciliationStatus { get; set; }
    }

    public enum ReconciliationStatus
    {
        BothSystems,      // Existe en MT y PW
        OnlyInMTParking,  // Falta en PW
        OnlyInPWPayments,  // Falta en MT
        All,
        BothSystemsAndMTParking
    }
}
