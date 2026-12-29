using Vettica.Maas.App.BankCo.Business.Interfaces.Base;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Business.Interfaces
{
    public interface IBankColombiaTransfersMovementsBetweenAccountsBusiness : IBusiness
    {
        Task<List<BankCoTransfersMovementsBetweenAccountsResponseDto>> RetrieveTransfersMovementsBetweenAccountsAsync(bool voidedTransaction,string relationShipId);
    }
}
