using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Data.IRepositories
{
    public interface IAplicationRepository
    {
        Task<T> InsertAsync<T>(T entity) where T : class;
        Task<T> UpdateAsync<T>(T entity) where T : class;
        Task<List<T>> InsertAsync<T>(List<T> entities) where T : class;
        Task<List<T>> UpdateAsync<T>(List<T> entities) where T : class;
        Task<T> UpdateEntityNotTrackingAsync<T>(T entity) where T : class;
        Task<List<T>> InserUpdateRangeAsync<T>(List<T> entities) where T : class;
        Task DeleteAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task DeleteRangeAsync<T>(List<T> entities) where T : class;
        Task<List<T>> UpdateEntitiesNotTrackingAsync<T>(List<T> entities) where T : class;
        Task<List<T>> GetListUniqueByCognitoUserIdAsync<T>(List<string> ids) where T : class;
        Task<List<T>> GetToListAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task<T> GetFirstOrDefaultAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task<T> GetLastFirstOrDefaultAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task<List<T>> GetToListOrderDescAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task<List<PWCustomerCardResponse>> GetListCardClientAsync(string cognitoUserId, string? cardType = null);
        Task<List<PWCustomerCardResponse>> GetListModuleCardClientAsync(string cognitoUserId, string? cardType = null);
    }
}
