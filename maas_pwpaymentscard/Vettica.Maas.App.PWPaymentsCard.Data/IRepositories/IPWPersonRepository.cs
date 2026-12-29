using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

namespace Vettica.Maas.App.PWPaymentsCard.Data.IRepositories
{
    public interface IPWPersonRepository
    {
        Task<PWPerson> RetrievePersonByCognitoUserId(string cognitoUserId);
        Task<PWPerson> UpdatePwPersonAsync(string cognitoUserId, PWPerson x);
    }
}
