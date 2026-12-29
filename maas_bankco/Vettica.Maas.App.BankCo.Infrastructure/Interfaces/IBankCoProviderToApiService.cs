using Vettica.Maas.App.BankCo.Infrastructure.Interfaces.Base;

namespace Vettica.Maas.App.BankCo.Infrastructure.Interfaces
{
    public interface IBankCoProviderToApiService : IService
    {
        string ReadFileCertificatePem();
        string ReadFileKeyPem();
        string GenerateJwtToBankCoApi();
        Task<string> GenerateUnsignedJwtToBankCoApiAsync();
    }
}
