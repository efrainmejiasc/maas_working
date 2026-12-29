using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.Interfaces
{
    public interface IAplicationRepositoryDataMaas
    {
        Task<T> InsertAsync<T>(T entity) where T : class;
        Task<T> UpdateAsync<T>(T entity) where T : class;
        Task<T> DeleteAsync<T>(T entity) where T : class;
        Task<List<T>> GetToListAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task<T> GetFirstOrDefaultAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task<T> GetLastOrDefaultAsync<T, TKey>(Expression<Func<T, bool>> functionLinq, Expression<Func<T, TKey>> orderBy) where T : class;
    }
}
