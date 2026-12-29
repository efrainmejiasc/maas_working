using Vettica.Maas.App.BankCo.Business.Interfaces.Base;

namespace Vettica.Maas.App.BankCo.Business.Interfaces.UserWallet
{
    public interface IPostPhoneConfirmBusiness : IBusiness
    {
        Task ValidarPhoneUserWalletByDocumentAsync(string documentType, string documentNumber, string phone, CancellationToken cancellationToken);
    }
}