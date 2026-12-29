using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

namespace Vettica.Maas.App.PWPaymentsCard.Data.IRepositories
{
    public interface IRestrictionAddCardRepository
    {
        Task<bool> DeletePwRestrictionCardAdd(int param);
        Task<List<PWCustomerCard>> RetrieveCustomerCardByToken(string pwResponseToken);
    }
}
