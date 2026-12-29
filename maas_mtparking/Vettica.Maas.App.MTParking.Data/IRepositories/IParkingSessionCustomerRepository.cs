using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Data.IRepositories
{
    public interface IParkingSessionCustomerRepository
    {
        Task<List<RetrieveCustomerWithSession>> CustomerToUnlocked();
        Task<List<RetrieveCustomerWithSession>> RetrieveWithActiveService();
        Task<List<RetrieveCustomerWithSession>> RetrievePendingRecordsGreater1Day();
        Task<RetrieveDataCardCustomerDto> RetrieveDataCardCustomer(string maasAppId);
        Task<MTParkingCustomer> UpdateMtParkingCustomerById(int id, bool automaticAccess);
        Task<List<MTParkingCreateSession>> RetrieveParkingCustomerServiceActive(string credentialType, string identifier);
        Task<List<RetrieveParkingCustomerServiceEndedLastResponse>> RetrieveSessionPendingByListSessionId(List<string> sessionId);
        Task<List<RetrieveParkingCustomerServiceEndedLastResponse>> RetrieveSessionPendingByCredential(string identifier, string type);
        Task<List<RetrieveParkingCustomerServiceEndedLastResponse>> RetrieveParkingCustomerServiceEndedLast(string credentialType, string identifier);
    }
}
