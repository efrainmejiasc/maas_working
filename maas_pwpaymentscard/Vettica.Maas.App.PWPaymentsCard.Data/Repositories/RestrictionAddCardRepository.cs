using Microsoft.EntityFrameworkCore;
using Vettica.Maas.App.PWPaymentsCard.Data.ContextDb;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

namespace Vettica.Maas.App.PWPaymentsCard.Data.Repositories
{
    public class RestrictionAddCardRepository : IRestrictionAddCardRepository
    {
        private readonly ApplicationContext _db;

        public RestrictionAddCardRepository(ApplicationContext db)
        {
            this._db = db;
        }

        public async Task<bool> DeletePwRestrictionCardAdd(int param)
        {
            // Calculamos la fecha de hace 24 horas.
            var twentyFourHoursAgo = DateTime.Now.AddHours(param);

            // Buscamos los registros que se crearon antes de hace 24 horas.
            var registerToDelete = await this._db.PWRestrictionAddCard
                                                  .Where(x => x.CreateDate <= twentyFourHoursAgo)
                                                  .ToListAsync();

            // Eliminamos esos registros.
            this._db.PWRestrictionAddCard.RemoveRange(registerToDelete);
            await this._db.SaveChangesAsync();

            return true;
        }

        public async Task<List<PWCustomerCard>> RetrieveCustomerCardByToken(string pwResponseToken)
        {
            return await this._db.PWCustomerCard.Where(x => x.PwResponseToken == pwResponseToken &&
                                                            x.Enabled)
                                                .GroupBy(x => x.CognitoUserId)
                                                .Select(g => g.OrderByDescending(x => x.CreateDate).First())
                                                .ToListAsync();
        }

    }
}
