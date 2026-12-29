using Vettica.Maas.App.BankCo.Business.Interfaces.Base;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response.UserWallet;

namespace Vettica.Maas.App.BankCo.Business.Interfaces.UserWallet
{
    public interface IGetInformationBusiness : IBusiness
    {
        Task<GetInformationUserWalletResponse> ObtenerInformationAsync(string firmware, string email, CancellationToken cancellationToken);
    }
}