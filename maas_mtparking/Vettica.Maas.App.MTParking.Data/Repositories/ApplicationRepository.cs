using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Vettica.Maas.App.MTParking.Data.ContextDb;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;

namespace Vettica.Maas.App.MTParking.Data.Repositories
{
    public class AplicationRepository : IAplicationRepository
    {
        private readonly ApplicationContext _db;

        public AplicationRepository(ApplicationContext db)
        {
            this._db = db;
        }

        public async Task<T> InsertAsync<T>(T entity) where T : class
        {
            await this._db.Set<T>().AddAsync(entity);
            await this._db.SaveChangesAsync();
            return entity;
        }

        public async Task<T> UpdateAsync<T>(T entity) where T : class
        {
            this._db.Entry(entity).State = EntityState.Modified;
            await this._db.SaveChangesAsync();
            return entity;
        }

        public async Task<List<T>> UpdateAsync<T>(List<T> entities) where T : class
        {
            foreach (var entity in entities)
            {
                this._db.Entry(entity).State = EntityState.Modified;
            }

            //await this.UpdateAsync(entities);
            await this._db.SaveChangesAsync();
            return entities;
        }

        public async Task DeleteAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class
        {
            var entityToDelete = await _db.Set<T>().FirstOrDefaultAsync(functionLinq);
            if (entityToDelete != null)
            {
                this._db.ChangeTracker.Entries<T>().ToList().ForEach(e => e.State = EntityState.Detached);
                this._db.Set<T>().Remove(entityToDelete);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<List<T>> GetToListAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class
        {
            return await this._db.Set<T>().Where(functionLinq).ToListAsync();
        }

        public async Task<T> GetFirstOrDefaultAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class
        {
            return await this._db.Set<T>().FirstOrDefaultAsync(functionLinq);
        }
        public async Task<T> GetLastFirstOrDefaultAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class
        {
            return await this._db.Set<T>().Where(functionLinq).OrderByDescending(x => EF.Property<DateTime>(x, "CreateDate")).FirstOrDefaultAsync();
        }

        public async Task<MTParkingCustomer> CustomerByCognitoUserId(string cognitoUserId)
        {
            Expression<Func<MTParkingCustomer, bool>> ex = e => e.CognitoUserId == cognitoUserId;
            return await this.GetFirstOrDefaultAsync<MTParkingCustomer>(ex);
        }

        public async Task<MTParkingCustomer> DeleteLogicAsync (string customerId)
        {
            var entityToDelete = await this._db.MTParkingCustomer
                                            .Where(e => e.CustomerId == customerId)
                                            .FirstOrDefaultAsync();
            if (entityToDelete != null)
            {
                entityToDelete.Enabled = false;
                this._db.Entry(entityToDelete).State = EntityState.Modified;
                await this._db.SaveChangesAsync();
            }

            return entityToDelete;
        }

        public async Task<T> UpdateEntityNotTrackingAsync<T>(T entity) where T : class
        {
            var keyProperty = _db.Model.FindEntityType(typeof(T)).FindPrimaryKey().Properties.FirstOrDefault();

            if (keyProperty == null)
                return null;

            var keyValue = typeof(T).GetProperty(keyProperty.Name).GetValue(entity);

            var existing = await _db.Set<T>().FindAsync(keyValue);
            if (existing != null)
            {
                this._db.Entry(existing).State = EntityState.Detached;
                this._db.Entry(entity).State = EntityState.Modified;
                await _db.SaveChangesAsync();
            }
            return entity;
        }


        public async Task<MTParkingCreateSession> UpdateCreateSessionAtomicAsync(string sessionId, string ally)
        {
            // Buscamos la sesión que NO esté finalizada aún
            var existingSession = await _db.MTParkingCreateSession
                .FirstOrDefaultAsync(s => s.SessionId == sessionId
                                       && s.Ally == ally
                                       && s.Amount > 0.0M
                                       && !s.EndedSession);

            if (existingSession != null)
            {
                existingSession.EndedSession = true;

                try
                {
                    await _db.SaveChangesAsync();
                    return existingSession;
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Si otra petición actualizó justo en medio, fallará aquí
                    return null;
                }
            }

            return null;
        }

        public void ClearTracker()
        {
            _db.ChangeTracker.Clear();
        }
    }
}
