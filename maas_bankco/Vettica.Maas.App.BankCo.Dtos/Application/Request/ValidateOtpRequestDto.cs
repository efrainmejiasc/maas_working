using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request
{
    public class ValidateOtpRequestDto : BankCoValidateOtpRequestDto
    {
        public string ip { get; set; }
        public string firmwareMobil { get; set; }
        //public string documtentNumber { get; set; }
    }
}
