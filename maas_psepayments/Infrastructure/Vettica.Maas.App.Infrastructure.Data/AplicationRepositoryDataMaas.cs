using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PsePayments.Core.Interfaces;

namespace Vettica.Maas.App.Infrastructure.Data
{
    public class AplicationRepositoryDataMaas : IAplicationRepositoryDataMaas
    {
        private readonly ApplicationDbContextMaas _db;
        public AplicationRepositoryDataMaas(ApplicationDbContextMaas db)
        {
            _db = db;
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

        public async Task<T> DeleteAsync<T>(T entity) where T : class
        {
            this._db.Set<T>().Remove(entity);
            await this._db.SaveChangesAsync();
            return entity;
        }

        public async Task<List<T>> GetToListAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class
        {
            return await this._db.Set<T>().Where(functionLinq).ToListAsync();
        }

        public async Task<T> GetFirstOrDefaultAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class
        {
            return await this._db.Set<T>().FirstOrDefaultAsync(functionLinq);
        }

        public async Task<T> GetLastOrDefaultAsync<T, TKey>(Expression<Func<T, bool>> functionLinq, Expression<Func<T, TKey>> orderBy) where T : class
        {
            return await this._db.Set<T>()
                         .Where(functionLinq)
                         .OrderBy(orderBy)
                         .LastOrDefaultAsync();
        }
    }
}
