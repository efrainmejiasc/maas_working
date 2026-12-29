namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoWSCustomerAuthenticateResponseDto : CommonPropertyResponseDto
    {
        public DataWSCustomerAuthenticateResponse data { get; set; }
    }

    public class CustomerAuthenticate
    {
        public SecurityWSCustomerAuthenticateResponse security { get; set; }
        public Token token { get; set; }
    }

    public class DataWSCustomerAuthenticateResponse
    {
        public CustomerAuthenticate customerAuthenticate { get; set; }
    }

    public class SecurityWSCustomerAuthenticateResponse
    {
        public string sessionToken { get; set; }
    }

    public class Token
    {
        public string answerCode { get; set; }
        public string responseDate { get; set; }
    }
}
