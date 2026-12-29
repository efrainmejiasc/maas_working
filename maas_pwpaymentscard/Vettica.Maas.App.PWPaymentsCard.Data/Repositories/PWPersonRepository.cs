using Microsoft.EntityFrameworkCore;
using Vettica.Maas.App.PWPaymentsCard.Data.ContextDb;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

namespace Vettica.Maas.App.PWPaymentsCard.Data.Repositories
{
    public class PWPersonRepository : IPWPersonRepository
    {
        private readonly ApplicationContext _db;
        public PWPersonRepository(ApplicationContext db)
        {
            this._db = db;
        }


        public async Task<PWPerson> UpdatePwPersonAsync(string cognitoUserId, PWPerson x)
        {
            var model = await this._db.PWPerson.Where(p => p.CognitoUserId == cognitoUserId).FirstOrDefaultAsync();

            if (model != null)
            {
                model.FirstName = x.FirstName;
                model.LastName = x.LastName;
                model.Email = x.Email;
                model.Phone = x.Phone;
                model.IdentificationNumber = x.IdentificationNumber;
                model.IdenfificationType = x.IdenfificationType;
                model.PwResponsePersonId = x.PwResponsePersonId;
                model.Enabled = true;

                this._db.PWPerson.Update(model);
                await this._db.SaveChangesAsync();
            }

            return model;
        }

        public async Task<PWPerson> RetrievePersonByCognitoUserId(string cognitoUserId)
        {
            return await this._db.PWPerson.Where(r => r.CognitoUserId == cognitoUserId && r.Enabled).FirstOrDefaultAsync();
        }

    }
}
