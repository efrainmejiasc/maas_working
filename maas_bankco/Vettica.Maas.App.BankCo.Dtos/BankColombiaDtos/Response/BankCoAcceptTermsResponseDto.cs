

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoAcceptTermsResponseDto :CommonPropertyResponseDto
    {
        public Data data { get; set; }
    }

    public class Data 
    {
        public Security  security { get; set; }
        public string profileCustomer { get; set; }
        public SecurityCodeInformation securityCodeInformation { get; set; }
        public DateTime acceptedDate { get; set; }
        public string startAcquisition { get; set; }
    }


    public class Security 
    {
        public string enrollmentKey { get; set; }
    }

    public class SecurityCodeInformation
    {
        public int numberTries { get; set; }
        public DateTime expirationDate { get; set; }
    }
}
