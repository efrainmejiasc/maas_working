using System.Linq.Expressions;
using Vettica.Maas.App.PsePayments.Core.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace Vettica.Maas.App.PsePayments.Core.Interfaces
{
    public interface IAplicationRepositoryData
    {
        Task<T> InsertAsync<T>(T entity) where T : class;
        Task<T> UpdateAsync<T>(T entity) where T : class;
        Task<T> DeleteAsync<T>(T entity) where T : class;
        Task<List<T>> GetToListAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task<T> GetFirstOrDefaultAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class;
        Task<Purchase?> GetPurchaseWithRelationsAsync(Expression<Func<Purchase, bool>> predicate);
        Task<T> GetLastOrDefaultAsync<T, TKey>(Expression<Func<T, bool>> functionLinq, Expression<Func<T, TKey>> orderBy) where T : class;
        Task<PaymentStatus> GetPaymentStatusByCode(int code);
        Task<List<Queue>> GetTop10OldestWithLockAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task<List<Payment>> GetPendingPaymentsAsync();
    }
}