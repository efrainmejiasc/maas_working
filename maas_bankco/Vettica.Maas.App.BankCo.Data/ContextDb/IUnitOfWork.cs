namespace Vettica.Maas.App.BankCo.Data.ContextDb
{
    public interface IUnitOfWork
    {
        public Task SaveChangesAsync(CancellationToken cancellationToken = default);
        public void Rollback();
        public void BeginTransaction();
        public void RegisterEntityToDetach(object entity);
    }
}
