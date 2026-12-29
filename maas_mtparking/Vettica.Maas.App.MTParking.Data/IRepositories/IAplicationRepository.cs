using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Vettica.Maas.App.MTParking.Data.ModelsContext;

namespace Vettica.Maas.App.MTParking.Data.IRepositories
{
    public interface IAplicationRepository
    {
        void ClearTracker();
        Task<T> InsertAsync<T>(T entity) where T : class;
        Task<T> UpdateAsync<T>(T entity) where T : class;
        Task<List<T>> UpdateAsync<T>(List<T> entities) where T : class;
        Task DeleteAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task<List<T>> GetToListAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task<T> GetFirstOrDefaultAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task<MTParkingCustomer> CustomerByCognitoUserId(string cognitoUserId);
        Task<T> GetLastFirstOrDefaultAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task<MTParkingCustomer> DeleteLogicAsync(string customerId);
        Task<T> UpdateEntityNotTrackingAsync<T>(T entity) where T : class;
        Task<MTParkingCreateSession> UpdateCreateSessionAtomicAsync(string sessionId, string ally);

    }
}
