using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

namespace Vettica.Maas.App.PWPaymentsCard.Data.IRepositories
{
    public interface IKmsTransportKeysRepository
    {
        Task<KmsTransportKey> GetKmsTransportKeys(int idKmsTransportKeys);
    }
}
