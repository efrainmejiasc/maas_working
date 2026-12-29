using Vettica.Maas.App.BankCo.Business.Interfaces.Base;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response.UserWallet;

namespace Vettica.Maas.App.BankCo.Business.Interfaces.UserWallet
{
    public interface IGetPhoneMaskedBusiness : IBusiness
    {
        Task<GetPhoneMaskedResponse> ObtenerPhoneUserWalletByDocumentAsync(string documentType, string documentNumber, CancellationToken cancellationToken);
    }
}