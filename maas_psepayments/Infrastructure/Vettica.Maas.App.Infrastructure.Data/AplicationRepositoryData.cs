using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Vettica.Maas.App.PsePayments.Core.Constants;
using Vettica.Maas.App.PsePayments.Core.Entities;
using Vettica.Maas.App.PsePayments.Core.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace Vettica.Maas.App.Infrastructure.Data
{
    public class AplicationRepositoryData : IAplicationRepositoryData
    {
        private readonly ApplicationDbContext _db;

        public AplicationRepositoryData(ApplicationDbContext db)
        {
            this._db = db;
        }

        public async Task<T> InsertAsync<T>(T entity) where T : class
        {
            await this._db.Set<T>().AddAsync(entity);
            await this._db.SaveChangesAsync();
            return entity;
        }

        public async Task<T> UpdateAsync<T>(T entity) where T : class
        {
            this._db.Entry(entity).State = EntityState.Modified;
            await this._db.SaveChangesAsync();
            return entity;
        }

        public async Task<T> DeleteAsync<T>(T entity) where T : class
        {
            this._db.Set<T>().Remove(entity);
            await this._db.SaveChangesAsync();
            return entity;
        }

        public async Task<List<T>> GetToListAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class
        {
            return await this._db.Set<T>().Where(functionLinq).ToListAsync();
        }

        public async Task<T> GetFirstOrDefaultAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class
        {
            return await this._db.Set<T>().FirstOrDefaultAsync(functionLinq);
        }
        public async Task<Purchase?> GetPurchaseWithRelationsAsync(Expression<Func<Purchase, bool>> predicate)
        {
            return await _db.Purchases
                .Include(p => p.Client)
                .Include(p => p.IdentificationType)
                .FirstOrDefaultAsync(predicate);
        }

        public async Task<T> GetLastOrDefaultAsync<T, TKey>(Expression<Func<T, bool>> functionLinq, Expression<Func<T, TKey>> orderBy) where T : class
        {
            return await this._db.Set<T>()
                         .Where(functionLinq)
                         .OrderBy(orderBy)
                         .LastOrDefaultAsync();
        }

        public async Task<PaymentStatus> GetPaymentStatusByCode(int code)
        {
            return await _db.PaymentStatuses
                .Where(ps => ps.PwStatusCode == code.ToString())
                .FirstAsync();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _db.Database.BeginTransactionAsync();
        }

        public async Task<List<Queue>> GetTop10OldestWithLockAsync()
        {
            //var limit = Variable.LIST_QUEBE_PROCESS;
            int list = Variable.LIST_QUEBE_PROCESS != null ? Variable.LIST_QUEBE_PROCESS : 60;
            Console.WriteLine("VARIABLE: " + list);
            // PostgreSQL Magic: FOR UPDATE SKIP LOCKED
            // Esto bloquea las filas leídas y si otro hilo entra, se salta estas y lee las siguientes.
            var sql = $@"
                SELECT * FROM ""cola"".""queue"" 
                ORDER BY ""systemdate"" ASC 
                LIMIT {list} 
                FOR UPDATE SKIP LOCKED";

            return await _db.Queues
                .FromSqlRaw(sql)
                .ToListAsync();
        }

        public async Task<List<Payment>> GetPendingPaymentsAsync()
        {
            var twentyMinutesAgo = DateTime.Now.AddMinutes(-20);

            // 3 es el pk_id de estado de pago pendiente que equivale a 35

            return await _db.Payments
                .Where(p => p.PaymentStatusId == 3 && p.CreateDate < twentyMinutesAgo)
                .OrderBy(p => p.CreateDate)
                .Take(100)
                .ToListAsync();
        }
    }
}