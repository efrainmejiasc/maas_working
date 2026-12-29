namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoWSCustomerValidateResponseDto : CommonPropertyResponseDto
    {
        public DataWSCustomerValidateResponse data { get; set; }
    }

    public class DataWSCustomerValidateResponse
    {
        public SecurityWSCustomerValidateResponse security { get; set; }
    }

    public class SecurityWSCustomerValidateResponse
    {
        public string urlAuthenticate { get; set; }
        public string enrollmentKey { get; set; }
    }
}
