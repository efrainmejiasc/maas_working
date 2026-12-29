using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.DataDocumentalModel.IRepositories
{
    public interface IAplicationDocumentalRepository<T> where T : class
    {
        Task<T> InsertAsync(T entity);
        Task<T> UpdateAsync(FilterDefinition<T> filter, UpdateDefinition<T> update);
        Task DeleteAsync(FilterDefinition<T> filter);
        Task<List<T>> GetToListAsync(Expression<Func<T, bool>> predicate);
        Task<T> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
    }
}
