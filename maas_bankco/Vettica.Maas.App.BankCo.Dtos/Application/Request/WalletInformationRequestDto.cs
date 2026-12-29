using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request
{
    public class WalletInformationRequestDto : BankCoWalletInformationRequestDto
    {
        public string ip { get; set; }
        public string firmwareMobil { get; set; }
        public string documentNumber { get; set; }
    }

}
