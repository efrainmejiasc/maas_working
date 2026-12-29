using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request
{
    public class WSWalletListProductRequestDto: BankCoWSWalletListProductRequestDto
    {
        public string firmwareMobil { get; set; }

        public string ip { get; set; }
    }
}
