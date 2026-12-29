using Vettica.Maas.App.BankCo.Infrastructure.Interfaces.Base;

namespace Vettica.Maas.App.BankCo.Infrastructure.Interfaces
{
    public interface IAwsKmsService : IService
    {
        Task<string> SignDataToApiBankCo(string plainText);
    }
}
