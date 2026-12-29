using Vettica.Maas.App.BankCo.Business.Interfaces.Base;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Business.Interfaces
{
    public interface IBankColombiaWSRetrieveTermsBusiness :IBusiness
    {
        Task<BankCoWSRetrieveTermsResponseDto> RetrieveTermsSyncAsync(string firmwareMobil);
    }
}
