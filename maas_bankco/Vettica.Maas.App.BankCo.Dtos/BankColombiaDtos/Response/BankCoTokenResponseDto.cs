namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoTokenResponseDto : CommonPropertyResponseDto
    {
        public string Token_Type { get; set; }
        public string Access_Token { get; set; }
        public string Scope { get; set; }
        public int Expires_In { get; set; }
        public int Consented_On { get; set; }
    }
}
