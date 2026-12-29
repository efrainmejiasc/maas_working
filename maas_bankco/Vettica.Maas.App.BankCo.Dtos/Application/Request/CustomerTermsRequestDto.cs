using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request
{
    public  class CustomerTermsRequestDto: BankCoCustomerTermsRequestDto
    {
        public string firmwareMobil { get; set; }

        public string ip { get; set; }
    }
}
