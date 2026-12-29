using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request
{
    public class CreateProductRequestDto : BankCoCreateProductRequestDto
    {
        public string firmwareMobil { get; set; }

        public string ip { get; set; }
        public string operatingSystem { get; set; }
        public string? deviceModel { get; set; }
        public string? osVersion { get; set; }
        public string? operator1 { get; set; }
    }
}
