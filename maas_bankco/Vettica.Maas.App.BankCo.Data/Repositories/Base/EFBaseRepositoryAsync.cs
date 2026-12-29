using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Linq.Expressions;
using Vettica.Maas.App.BankCo.Data.ContextDb;

namespace Vettica.Maas.App.BankCo.Data.Repositories.Base
{
    public class EFBaseRepositoryAsync<T, ID> : ICrudRepositoryAsync<T, ID> where T : class, new()
    {
        protected ApplicationContext Context;

        protected DbSet<T> DbSet { get; }

        public EFBaseRepositoryAsync(ApplicationContext context)
        {
            Context = context;
            DbSet = Context.Set<T>();
        }

        public async Task<T> GetByIdAsync(ID id, CancellationToken cancellationToken)
        {
            return await DbSet.FindAsync(id, cancellationToken);
        }

        public async Task<List<T>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await DbSet.ToListAsync(cancellationToken);
        }

        public T Add(T entity)
        {
            EntityEntry<T> entityEntry = DbSet.Add(entity);
            return entityEntry.Entity;
        }

        public T Update(T entity)
        {
            EntityEntry<T> entityEntry = DbSet.Update(entity);
            return entityEntry.Entity;
        }

        public T Delete(T entity)
        {
            DbSet.Remove(entity);

            return entity;
        }

        public async Task<List<T>> GetWithPredicateAsync(Expression<Func<T, bool>> predicado, CancellationToken cancellationToken)
        {
            return await DbSet.Where(predicado).ToListAsync(cancellationToken);
        }

        public IQueryable<T> Get(Expression<Func<T, bool>> filter = null, string includeProperties = "")
        {
            IQueryable<T> queryable = Includes(includeProperties);
            if (filter != null)
            {
                queryable = queryable.Where(filter);
            }

            return queryable;
        }

        private IQueryable<T> Includes(string includeProperties)
        {
            IQueryable<T> result = DbSet.AsQueryable();
            string[] array = includeProperties.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string navigationPropertyPath in array)
            {
                result = DbSet.Include(navigationPropertyPath);
            }

            return result;
        }
    }
}