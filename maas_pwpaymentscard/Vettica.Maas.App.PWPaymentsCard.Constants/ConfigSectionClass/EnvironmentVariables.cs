namespace Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass
{
    public class EnvironmentVariables
    {
        public bool ExecuteTask { get; set; }
        public int TaskRecoveryIntervalMinDay { get; set; }
        public int TaskRecoveryIntervalMaxDay { get; set; }
        public int HoursAgo { get; set; }
        public int TaskRestrictionIntervalMinutes { get; set; }
        public int TaskMarginMinutes { get; set; }
        public int TaskRetryCancelIntervalMinDay { get; set; }
        public int TaskRetryCancelIntervalMaxDay { get; set; }
        public string TaskCroneRetryPayment { get; set; }
        public string TaskCroneOnDemanQuotePaymentNumDays { get; set; }
        public int TimeDayRestrictionAddCard { get; set; }
        public string TaskCroneResetPwRestrictionCard { get; set; }
        public string TaskCroneDisabledCardExpire { get; set; }
        public int DelayAfterCanceled { get; set; }


        public int NumRestrictionAccountCard { get; set; }
        public int NumRestrictionAddCardDay { get; set; }
        public int NumRestrictionRequestByCardDay { get; set; }
        public int NumRestrictionRequestByCognitoUserIdDay { get; set; }
        public int NumRestrictionTotalCard { get; set; }
        public int NumRestrictionTotalTDC { get; set; }
        public int NumRestrictionTotalTDD => NumRestrictionTotalCard - NumRestrictionTotalTDC;

    }
}
