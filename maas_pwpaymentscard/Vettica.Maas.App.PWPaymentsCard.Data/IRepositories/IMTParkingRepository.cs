using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

namespace Vettica.Maas.App.PWPaymentsCard.Data.IRepositories
{
    public interface IMTParkingRepository
    {
        Task<List<MTCustomerParkingSessionInfo>> RetrieveCustomerParkingSessionInfoAsync(string cognitoUserId);
        Task<List<PWCustomerCard>> FilterCardsWithoutActiveServiceAsync(List<PWCustomerCard> pwCustomerCards, List<string> cognitoUserIds);
    }
}
