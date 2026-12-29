using System.Linq.Expressions;

namespace Vettica.Maas.App.BankCo.Data.Repositories.Base
{
    public interface ICrudRepositoryAsync<T, ID>
    {
        Task<T> GetByIdAsync(ID id, CancellationToken cancellationToken);
        Task<List<T>> GetAllAsync(CancellationToken cancellationToken);
        Task<List<T>> GetWithPredicateAsync(Expression<Func<T, bool>> predicado, CancellationToken cancellationToken);
        IQueryable<T> Get(Expression<Func<T, bool>> filter = null, string includeProperties = "");
        T Add(T entity);
        T Update(T entity);
        T Delete(T entity);
    }
}