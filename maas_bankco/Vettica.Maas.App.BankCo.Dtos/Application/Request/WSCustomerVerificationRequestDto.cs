using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;

namespace Vettica.Maas.App.BankCo.Dtos.Application.Request
{
    public class WSCustomerVerificationRequestDto : BankCoWSCustomerValidateRequestDto
    {
        public string ip { get; set; }
        public string firmwareMobil { get; set; }
    }
}
