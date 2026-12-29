using Vettica.Maas.App.BankCo.Business.Interfaces.Base;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response.UserWallet;


namespace Vettica.Maas.App.BankCo.Business.Interfaces.UserWallet
{
    public interface IPostEventCounterBusiness : IBusiness
    {
        Task<PostEventCounterResponse> EventCounter(string eventName, CancellationToken cancellationToken);
    }
}