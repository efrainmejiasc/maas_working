using Vettica.Maas.App.BankCo.Business.Interfaces.Base;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Business.Interfaces
{
    public interface IBankColombiaFinancialInstitutionBusiness: IBusiness
    {
        Task<BankCoFinancialInstitutionsResponseDto> RetrieveFinancialInstitutionsAsync(string firmwareMobil, string ip);
    }
}
