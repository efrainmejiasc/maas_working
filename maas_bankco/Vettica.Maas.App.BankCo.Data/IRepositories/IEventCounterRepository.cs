using Vettica.Maas.App.BankCo.Data.IRepositories.Base;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Data.Repositories.Base;

namespace Vettica.Maas.App.BankCo.Data.IRepositories
{
    public interface IEventCounterRepository : ICrudRepositoryAsync<EventCounter, long>, IRepository
    {
    }
}