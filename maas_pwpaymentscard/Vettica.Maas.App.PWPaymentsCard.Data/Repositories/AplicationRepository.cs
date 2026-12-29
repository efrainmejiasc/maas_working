using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Collections.Generic;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Data.ContextDb;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Data.Repositories
{
    public class AplicationRepository : IAplicationRepository
    {
        private readonly ApplicationContext _db;

        public AplicationRepository(ApplicationContext db)
        {
            this._db = db;
        }

        public async Task<T> InsertAsync<T>(T entity) where T : class
        {
            await this._db.Set<T>().AddAsync(entity);
            await this._db.SaveChangesAsync();
            return entity;
        }

        public async Task<List<T>> InsertAsync<T>(List<T> entities) where T : class
        {
            await _db.Set<T>().AddRangeAsync(entities);
            await _db.SaveChangesAsync();
            return entities;
        }

        public async Task<T> UpdateAsync<T>(T entity) where T : class
        {
            this._db.Entry(entity).State = EntityState.Modified;
            await this._db.SaveChangesAsync();
            return entity;
        }

        public async Task<List<T>> UpdateAsync<T>(List<T> entities) where T : class
        {
            foreach (var entity in entities)
            {
                this._db.Entry(entity).State = EntityState.Modified;
            }
            await this._db.SaveChangesAsync();
            return entities;
        }

        public async Task<List<T>> InserUpdateRangeAsync<T>(List<T> entities) where T : class
        {
            this._db.UpdateRange(entities);
            await this._db.SaveChangesAsync();
            return entities;
        }

        public async Task<T> UpdateEntityNotTrackingAsync<T>(T entity) where T : class
        {
            var keyProperty = _db.Model.FindEntityType(typeof(T)).FindPrimaryKey().Properties.FirstOrDefault();

            if (keyProperty == null)
                return null;

            var keyValue = typeof(T).GetProperty(keyProperty.Name).GetValue(entity);

            var existing = await _db.Set<T>().FindAsync(keyValue);
            if (existing != null)
            {
                this._db.Entry(existing).State = EntityState.Detached;
                this._db.Entry(entity).State = EntityState.Modified;
                await _db.SaveChangesAsync();
            }
            return entity;
        }

        public async Task<List<T>> UpdateEntitiesNotTrackingAsync<T>(List<T> entities) where T : class
        {
            var entityType = _db.Model.FindEntityType(typeof(T));
            var keyProperty = entityType.FindPrimaryKey().Properties.FirstOrDefault();
            if (keyProperty == null)
                return null;

            foreach (var entity in entities)
            {
                var keyValue = typeof(T).GetProperty(keyProperty.Name).GetValue(entity);
                var existing = await _db.Set<T>().FindAsync(keyValue);
                if (existing != null)
                {
                    this._db.Entry(existing).State = EntityState.Detached;
                    this._db.Entry(entity).State = EntityState.Modified;
                }
            }
            await _db.SaveChangesAsync();
            return entities;
        }

        public async Task DeleteAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class
        {
            var entityToDelete = await _db.Set<T>().FirstOrDefaultAsync(functionLinq);
            if (entityToDelete != null)
            {
                this._db.ChangeTracker.Entries<T>().ToList().ForEach(e => e.State = EntityState.Detached);
                this._db.Set<T>().Remove(entityToDelete);
                await _db.SaveChangesAsync();
            }
        }

        public async Task DeleteRangeAsync<T>(List<T> entities) where T : class
        {
            if (entities == null || !entities.Any())
                return;

            this._db.ChangeTracker.Entries<T>().ToList().ForEach(e => e.State = EntityState.Detached);
            _db.Set<T>().RemoveRange(entities);
            await _db.SaveChangesAsync();
        }

        public async Task<List<T>> GetToListAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class
        {
            return await this._db.Set<T>().Where(functionLinq).ToListAsync();
        }

        public async Task<List<T>> GetToListOrderDescAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class
        {
            return await this._db.Set<T>().Where(functionLinq).OrderByDescending(x => EF.Property<DateTime>(x, "CreateDate")).ToListAsync();
        }

        public async Task<T> GetFirstOrDefaultAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class
        {
            return await this._db.Set<T>().AsNoTracking().FirstOrDefaultAsync(functionLinq);
        }

        public async Task<T> GetLastFirstOrDefaultAsync<T>(Expression<Func<T, bool>> functionLinq) where T : class
        {
            return await this._db.Set<T>().Where(functionLinq).OrderByDescending(x => EF.Property<DateTime>(x, "CreateDate")).FirstOrDefaultAsync();
        }

        public async Task<List<T>> GetListUniqueByCognitoUserIdAsync<T>(List<string> ids) where T : class
        {
            var guidIds = ids.Select(Guid.Parse).ToList();

            return await _db.Set<T>().Where(x => guidIds.Contains(EF.Property<Guid>(x, "CognitoUserId")))
                                     .OrderByDescending(x => EF.Property<DateTime>(x, "CreateDate"))
                                     .DistinctBy(x => EF.Property<Guid>(x, "CognitoUserId"))
                                     .ToListAsync();
        }


        #region RetrieveCardClient

        public async Task<List<PWCustomerCardResponse>> GetListModuleCardClientAsync(string cognitoUserId, string? cardType = null)
        {
            cardType = cardType?.ToLower() switch
            {
                "d" => "Debito",
                "c" => "Credito",
                "null" => null,
                _ => cardType
            };

            // Consulta base común
            var query = from card in this._db.PWCustomerCard
                        from userCard in this._db.ModulePaymentMethodUserCard
                            .Where(uc => uc.CognitoUserId == card.CognitoUserId
                                      && uc.PwCustomerCardId == card.PwCustomerCardId
                                      && uc.Enabled)
                            .DefaultIfEmpty()
                        from module in this._db.ModulePaymentMethodCard
                            .Where(m => userCard != null
                                      && m.ModulePaymentMethodCardId == userCard.ModulePaymentMethodCardId
                                      && m.Enabled)
                            .DefaultIfEmpty()
                        where card.CognitoUserId == cognitoUserId
                              && card.Enabled
                        select new { card, userCard, module };

            // Aplicar filtro de cardType si existe
            if (!string.IsNullOrEmpty(cardType))
                query = query.Where(x => x.card.CardType == cardType);

            var data = await query.ToListAsync();

            // Crear una entrada por cada combinación tarjeta-módulo
            var cards = data
                .Where(x => x.userCard != null && x.module != null) // Solo registros con módulo válido
                .Select(x => new PWCustomerCardResponse
                {
                    PwCustomerCardId = x.card.PwCustomerCardId,
                    CreateDate = x.card.CreateDate,
                    PwResponseBrand = x.card.PwResponseBrand,
                    PwResponseBank = x.card.PwResponseBank,
                    CardLastFourNumber = x.card.CardLastFourNumber,
                    CardExpiration = x.card.CardExpiration,
                    CardType = x.card.CardType,
                    DefaultCard = x.card.DefaultCard,
                    ModulePaymentMethodCardId = x.userCard.ModulePaymentMethodCardId,
                    ModuleName = x.module.ModuleName,
                    ModulePaymentMethodUserCardId = x.userCard.ModulePaymentMethodUserCardId
                })
                .OrderByDescending(x => x.CreateDate)
                .ToList();

            // También incluir tarjetas sin módulos (si es requerido)
            var cardsWithoutModules = data
                .Where(x => x.userCard == null || x.module == null)
                .GroupBy(x => x.card.PwCustomerCardId)
                .Select(g => new PWCustomerCardResponse
                {
                    PwCustomerCardId = g.Key,
                    CreateDate = g.First().card.CreateDate,
                    PwResponseBrand = g.First().card.PwResponseBrand,
                    PwResponseBank = g.First().card.PwResponseBank,
                    CardLastFourNumber = g.First().card.CardLastFourNumber,
                    CardExpiration = g.First().card.CardExpiration,
                    CardType = g.First().card.CardType,
                    DefaultCard = g.First().card.DefaultCard,
                    ModulePaymentMethodCardId = 0,
                    ModuleName = null,
                    ModulePaymentMethodUserCardId = 0
                })
                .ToList();

            // Combinar ambas listas
            var allCards = cards.Concat(cardsWithoutModules)
                               .OrderByDescending(x => x.CreateDate)
                               .ToList();

            var result = AssignDefaultCard(allCards);
            return result;
        }
        public async Task<List<PWCustomerCardResponse>> GetListCardClientAsync(string cognitoUserId, string? cardType = null)
        {
            cardType = cardType?.ToLower() switch
            {
                "d" => "Debito",
                "c" => "Credito",
                "null" => null,
                _ => cardType
            };

            List<PWCustomerCardResponse> lst;

            if (string.IsNullOrEmpty(cardType) || cardType is null)
                lst = await this._db.PWCustomerCard.Where(customerCard => customerCard.CognitoUserId == cognitoUserId &&
                                                                          customerCard.Enabled)
                                                    .Select(x => new
                                                    {
                                                        x.PwCustomerCardId,
                                                        x.CreateDate,
                                                        x.PwResponseBrand,
                                                        x.PwResponseBank,
                                                        x.CardLastFourNumber,
                                                        x.CardExpiration,
                                                        x.CardType
                                                    }).Distinct()
                                                      .OrderByDescending(x => x.CreateDate)
                                                      .Select(x => new PWCustomerCardResponse
                                                      {
                                                          PwCustomerCardId = x.PwCustomerCardId,
                                                          CreateDate = x.CreateDate,
                                                          PwResponseBrand = x.PwResponseBrand,
                                                          PwResponseBank = x.PwResponseBank,
                                                          CardLastFourNumber = x.CardLastFourNumber,
                                                          CardExpiration = x.CardExpiration,
                                                          CardType = x.CardType,
                                                          DefaultCard = false
                                                      }).ToListAsync();
            else
                lst = await this._db.PWCustomerCard.Where(customerCard => customerCard.CognitoUserId == cognitoUserId &&
                                                          customerCard.Enabled &&
                                                          customerCard.CardType == cardType)
                                                   .Select(x => new
                                                   {
                                                       x.PwCustomerCardId,
                                                       x.CreateDate,
                                                       x.PwResponseBrand,
                                                       x.PwResponseBank,
                                                       x.CardLastFourNumber,
                                                       x.CardExpiration,
                                                       x.CardType
                                                   })
                                                   .Distinct()
                                                   .OrderByDescending(x => x.CreateDate)
                                                   .Select(x => new PWCustomerCardResponse
                                                   {
                                                       PwCustomerCardId = x.PwCustomerCardId,
                                                       CreateDate = x.CreateDate,
                                                       PwResponseBrand = x.PwResponseBrand,
                                                       PwResponseBank = x.PwResponseBank,
                                                       CardLastFourNumber = x.CardLastFourNumber,
                                                       CardExpiration = x.CardExpiration,
                                                       CardType = x.CardType,
                                                       DefaultCard = false
                                                   }).ToListAsync();




            var uniqueList = new List<PWCustomerCardResponse>();
            foreach (var item in lst)
            {
                if (!uniqueList.Any(x => x.CardLastFourNumber == item.CardLastFourNumber && x.CardExpiration == item.CardExpiration))
                    uniqueList.Add(item);
            }

            return uniqueList;
        }

        public static List<PWCustomerCardResponse> AssignDefaultCard(List<PWCustomerCardResponse> cards)
        {
            if (cards == null || cards.Count == 0)
                return cards;

            if (cards.Count == 1)
                cards[0].DefaultCard = true;
            else if (cards.Count == 2)
            {
                var card1 = cards[0];
                var card2 = cards[1];

                bool card1IsCredito = string.Equals(card1.CardType, "Credito", StringComparison.OrdinalIgnoreCase);
                bool card2IsCredito = string.Equals(card2.CardType, "Credito", StringComparison.OrdinalIgnoreCase);

                if (card1IsCredito && card2IsCredito)
                {
                    // Ambas son credito -> asignar true a la tarjeta con mayor CreateDate
                    if (card1.CreateDate > card2.CreateDate)
                        card1.DefaultCard = true;
                    else
                        card2.DefaultCard = true;
                }
                else if (card1IsCredito || card2IsCredito)
                {
                    // Una credito y otra debito -> credito default
                    if (card1IsCredito)
                        card1.DefaultCard = true;
                    else
                        card2.DefaultCard = true;
                }
                else
                {
                    // Ambas son debito -> asignar true a la tarjeta con mayor CreateDate
                    if (card1.CreateDate > card2.CreateDate)
                        card1.DefaultCard = true;
                    else
                        card2.DefaultCard = true;
                }
            }
            else
            {
                // Más de 2 tarjetas:
                // Buscar la tarjeta credito con mayor CreateDate
                var lastCreditoCard = cards
                    .Where(c => string.Equals(c.CardType, "Credito", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(c => c.CreateDate)
                    .FirstOrDefault();

                if (lastCreditoCard != null)
                {
                    lastCreditoCard.DefaultCard = true;
                }
                else
                {
                    // Si no hay tarjeta credito, buscar la tarjeta debito con mayor CreateDate
                    var lastDebitCard = cards
                   .Where(c => string.Equals(c.CardType, "Debito", StringComparison.OrdinalIgnoreCase))
                   .OrderByDescending(c => c.CreateDate)
                   .FirstOrDefault();
                    if (lastDebitCard != null)
                    {
                        lastDebitCard.DefaultCard = true;
                    }
                }

            }

            return cards;
        }

        #endregion

    }
}
