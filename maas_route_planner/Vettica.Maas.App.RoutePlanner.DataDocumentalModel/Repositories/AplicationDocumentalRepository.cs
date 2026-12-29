using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass;
using Vettica.Maas.App.RoutePlanner.DataDocumentalModel.ContextDb;
using Vettica.Maas.App.RoutePlanner.DataDocumentalModel.IRepositories;

namespace Vettica.Maas.App.RoutePlanner.DataDocumentalModel.Repositories
{
    public class AplicationDocumentalRepository <T> : IAplicationDocumentalRepository<T> where T : class
    {
        private readonly IMongoCollection<T> _collection;
        private readonly ConnectionStrings _connectionStrings;

        public AplicationDocumentalRepository(AplicationDocumentalContext context,
                                              ConnectionStrings connectionStrings)
        {
            _connectionStrings = connectionStrings;
            _collection = context.GetCollection<T>(_connectionStrings.DocumentalDataBaseName);
        }

        public async Task<T> InsertAsync(T entity)
        {
            await _collection.InsertOneAsync(entity);

            // Verificar si el registro se insertó correctamente
            var filter = Builders<T>.Filter.Eq("_id", entity.GetType().GetProperty("Id")?.GetValue(entity));
            var insertedEntity = await _collection.Find(filter).FirstOrDefaultAsync();

            return insertedEntity ?? throw new Exception("Error al insertar el registro en DocumentDB.");
            //return entity;
        }

        public async Task<T> UpdateAsync(FilterDefinition<T> filter, UpdateDefinition<T> update)
        {
            return await _collection.FindOneAndUpdateAsync(filter, update);
        }

        public async Task DeleteAsync(FilterDefinition<T> filter)
        {
            await _collection.DeleteOneAsync(filter);
        }

        public async Task<List<T>> GetToListAsync(Expression<Func<T, bool>> predicate)
        {
            return await _collection.Find(predicate).ToListAsync();
        }

        public async Task<T> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        {
            return await _collection.Find(predicate).FirstOrDefaultAsync();
        }
    }
}
