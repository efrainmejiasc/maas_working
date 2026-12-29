using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Vettica.Maas.App.BankCo.Data.ContextDb
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationContext _dbContext;
        private IDbContextTransaction _transaction;
        private List<object> _entitiesToDetach;

        public UnitOfWork(ApplicationContext dbContext)
        {
            _dbContext = dbContext;
            _entitiesToDetach = new List<object>();
        }

        public void BeginTransaction()
        {
            _transaction = _dbContext.Database.BeginTransaction();
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
                _transaction?.Commit();
            }
            catch (Exception)
            {
                Rollback();
                throw;
            }
            finally
            {
                DetachEntities();
            }
        }

        public void Rollback()
        {
            if (_transaction != null)
            {
                _transaction.Rollback();
                return;
            }

            // Deshacer los cambios en el DbContext
            foreach (var entry in _dbContext.ChangeTracker.Entries())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.State = EntityState.Detached;
                        break;
                    case EntityState.Modified:
                    case EntityState.Deleted:
                        entry.Reload();
                        break;
                }
            }
        }

        public void RegisterEntityToDetach(object entity)
        {
            _entitiesToDetach.Add(entity);
        }

        private void DetachEntities()
        {
            foreach (var entity in _entitiesToDetach)
            {
                _dbContext.Entry(entity).State = EntityState.Detached;
            }
        }
    }
}
