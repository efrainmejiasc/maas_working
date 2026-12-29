namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public  class BankCoValidateOtpResponseDto : CommonPropertyResponseDto
    {
        public DataValidateOtpResponse data { get; set; }
        public MetaDataValidateOtpResponse meta { get; set; }
    }

    public class DataValidateOtpResponse
    {
        public Security security { get; set; }
        public bool requiredSecurityCode { get; set; }
        public SecurityCodeInformation securityCodeInformation { get; set; }

    }

    public class MetaDataValidateOtpResponse
    {
        public DateTime _requestDateTime { get; set; }
        public string _applicationId { get; set; }
        public string _messageId { get; set; }
    }

    public class SecurityDataValidateOtpResponse
    {
        public string enrollmentKey { get; set; }
    }

    public class SecurityCodeInformationDataValidateOtpResponse
    {
        public int numberTries { get; set; }
        public DateTime expirationDate { get; set; }
    }
}
