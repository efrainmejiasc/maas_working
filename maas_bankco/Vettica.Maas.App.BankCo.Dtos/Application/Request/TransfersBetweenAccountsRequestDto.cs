using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;

namespace Vettica.Maas.App.BankCo.Dtos.Application.Request
{
    public  class TransfersBetweenAccountsRequestDto : BankCoTransfersBetweenAccountsRequestDto
    {
        public string ip { get; set; }
        public string firmwareMobil { get; set; }
        public string documentNumber { get; set; }
        public string concepto { get; set; }
    }
}
