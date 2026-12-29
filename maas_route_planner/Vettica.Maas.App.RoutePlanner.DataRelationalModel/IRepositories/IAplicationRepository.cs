using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.ModelContext;

namespace Vettica.Maas.App.RoutePlanner.DataRelationalModel.IRepositories
{
    public interface IAplicationRepository
    {
        Task<T> InsertAsync<T>(T entity) where T : class;
        Task<T> UpdateAsync<T>(T entity) where T : class;
        Task<List<T>> UpdateAsync<T>(List<T> entities) where T : class;
        Task DeleteAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task<List<T>> GetToListAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task<T> GetFirstOrDefaultAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task<List<RPCustomerTrip>> GetLatestUniqueTripsAsync(string cognitoUserId, int allyClientId, int numReg);

    }
}
