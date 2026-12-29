using Microsoft.EntityFrameworkCore;
using Vettica.Maas.App.PWPaymentsCard.Data.ContextDb;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

namespace Vettica.Maas.App.PWPaymentsCard.Data.Repositories
{
    public class KmsTransportKeysRepository : IKmsTransportKeysRepository
    {
        private readonly ApplicationContext _db;
        public KmsTransportKeysRepository(ApplicationContext db)
        {
            this._db = db;
        }


        public async Task<KmsTransportKey> GetKmsTransportKeys(int idKmsTransportKeys)
        {
            return await this._db.KmsTransportKeys.Where(x => x.Id == idKmsTransportKeys).FirstOrDefaultAsync();
        }
    }
}
