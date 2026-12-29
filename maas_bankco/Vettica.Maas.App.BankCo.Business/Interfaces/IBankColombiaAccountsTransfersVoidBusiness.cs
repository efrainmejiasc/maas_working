using Vettica.Maas.App.BankCo.Business.Interfaces.Base;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Business.Interfaces
{
    public interface IBankColombiaAccountsTransfersVoidBusiness: IBusiness
    {
        Task<BankCoAccountsTransfersVoidResponseDto> AccountsTransfersVoidBusinessAsync(AccountsTransfersVoidRequestDto model);
    }
}
