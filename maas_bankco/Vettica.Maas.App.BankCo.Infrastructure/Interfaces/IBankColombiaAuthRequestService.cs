using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces.Base;

namespace Vettica.Maas.App.BankCo.Infrastructure.Interfaces
{
    public interface IBankColombiaAuthRequestService : IService
    {
        Task<BankCoTokenResponseDto> GetAccessTokenAuthBankColombia(string scope);
    }
}
