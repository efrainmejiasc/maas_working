using Vettica.Maas.App.BankCo.Business.Interfaces.Base;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Business.Interfaces
{
    public interface IBankColombiaWSListProductBusiness:IBusiness
    {
        Task<BankCoWSWalletListProductResponseDto> WalletListProductSyncAsync(WSWalletListProductRequestDto model);

    }
}
