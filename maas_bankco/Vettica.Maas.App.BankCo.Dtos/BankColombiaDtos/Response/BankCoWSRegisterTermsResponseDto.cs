namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoWSRegisterTermsResponseDto : CommonPropertyResponseDto
    {
        //public string respuesta {  get; set; }
        public DataWSRegisterTermsResponse data { get; set; }
    }

    public class DataWSRegisterTermsResponse
    {
        public SecurityWSRegisterTermsResponse security { get; set; }
    }

    public class SecurityWSRegisterTermsResponse
    {
        public string enrollmentKey { get; set; }
    }
}
