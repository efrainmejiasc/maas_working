using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.ContextDb;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.IRepositories;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.ModelContext;

namespace Vettica.Maas.App.RoutePlanner.DataRelationalModel.Repositories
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

        public async Task<List<RPCustomerTrip>> GetLatestUniqueTripsAsync(string cognitoUserId, int allyClientId, int numReg)
        {
            var query = await _db.RPCustomerTrip.Where(e => e.CognitoUserId == cognitoUserId && e.RPClientId == allyClientId)
                                                .OrderByDescending(e => e.CreateDate)
                                                .ToListAsync();

            // Agrupar por latitud y longitud para evitar duplicados
            var uniqueTrips = query.GroupBy(e => new { e.Latitude, e.Longitude })
                                   .Select(g => g.First()) // Seleccionar el primer registro por grupo (más reciente)
                                   .Take(numReg) // Tomar los 3 primeros registros únicos
                                   .ToList();

            return uniqueTrips;
        }


    }
}
