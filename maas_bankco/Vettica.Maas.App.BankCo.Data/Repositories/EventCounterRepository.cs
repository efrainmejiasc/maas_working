using Vettica.Maas.App.BankCo.Data.Repositories.Base;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Data.ContextDb;
using Vettica.Maas.App.BankCo.Data.IRepositories;

namespace Vettica.Maas.App.BankCo.Data.Repositories
{
    public class EventCounterRepository : EFBaseRepositoryAsync<EventCounter, long>, IEventCounterRepository
    {
        public EventCounterRepository(ApplicationContext context) : base(context)
        {
        }
    }
}
