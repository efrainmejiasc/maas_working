using Microsoft.EntityFrameworkCore;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.ContextDb;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.Models;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Data.Repositories
{
    public class TaskRecoveryPaymentRepository : ITaskRecoveryPaymentRepository
    {
        private readonly ApplicationContext _applicationContext;
        private readonly EnvironmentVariables _environmentVariables;

        public TaskRecoveryPaymentRepository(ApplicationContext applicationContext,
                                             EnvironmentVariables environmentVariables)
        {
            this._applicationContext = applicationContext;
            this._environmentVariables = environmentVariables;
        }


        public async Task<List<PWCustomerCardResponse>> GetListModuleCardClientAsync(List<string> cognitosUserIds, string? cardType = null)
        {
            cardType = cardType?.ToLower() switch
            {
                "d" => "Debito",
                "c" => "Credito",
                "null" => null,
                _ => cardType
            };

            // Consulta base común
            var query = from card in this._applicationContext.PWCustomerCard
                        from userCard in this._applicationContext.ModulePaymentMethodUserCard
                            .Where(uc => uc.CognitoUserId == card.CognitoUserId
                                      && uc.PwCustomerCardId == card.PwCustomerCardId
                                      && uc.Enabled)
                            .DefaultIfEmpty()
                        from module in this._applicationContext.ModulePaymentMethodCard
                            .Where(m => userCard != null
                                      && m.ModulePaymentMethodCardId == userCard.ModulePaymentMethodCardId
                                      && m.Enabled)
                            .DefaultIfEmpty()
                        where cognitosUserIds.Contains(card.CognitoUserId)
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
                    ModulePaymentMethodUserCardId = x.userCard.ModulePaymentMethodUserCardId,
                    CognitoUserId = x.userCard.CognitoUserId,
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
                    ModulePaymentMethodUserCardId = 0,
                    CognitoUserId = g.First().card.CognitoUserId,
                })
                .ToList();

            // Combinar ambas listas
            var allCards = cards.Concat(cardsWithoutModules)
                               .OrderByDescending(x => x.CreateDate)
                               .ToList();

            var result = AssignDefaultCard(allCards);
            return result;
        }

        private static List<PWCustomerCardResponse> AssignDefaultCard(List<PWCustomerCardResponse> cards)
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
                    lastCreditoCard.DefaultCard = true;

                else
                {
                    // Si no hay tarjeta credito, buscar la tarjeta debito con mayor CreateDate
                    var lastDebitCard = cards
                                             .Where(c => string.Equals(c.CardType, "Debito", StringComparison.OrdinalIgnoreCase))
                                             .OrderByDescending(c => c.CreateDate)
                                             .FirstOrDefault();
                    if (lastDebitCard != null)
                        lastDebitCard.DefaultCard = true;

                }

            }

            return cards;
        }

        public async Task<PWDeferredTransaction> RetrievePWDeferredTransactionAsync(int pwDeferredTransactionId)
        {
            var deferred = await this._applicationContext.PWDeferredTransaction
                                         .Where(x => x.PwDeferredTransactionId == pwDeferredTransactionId)
                                         .FirstOrDefaultAsync();
            return deferred;
        }

        public async Task<PWTransaction> RetrievePWTransactionAsync(string pwResponseTransactionId)
        {
            var transaction = await this._applicationContext.PWTransaction
                                         .Where(x => x.PwResponseTransactionId == pwResponseTransactionId)
                                         .FirstOrDefaultAsync();
            return transaction;
        }


        public async Task<DeferredPaymentPendingModel> RetrieveDeferredPaymentPendingAsync(string cognitoUserId, string orderUuid)
        {
            var result = await (from t in this._applicationContext.PWTransaction
                                join otc in this._applicationContext.PWOrderTcClient on
                                t.PwResponseTransactionId equals otc.Reference
                                join eotc in this._applicationContext.PWExecuteOrderTcClient on
                                otc.PwResponseUuid equals eotc.OrderUuid
                                where otc.PwResponseStatus == "CREATED" &&
                                otc.PwCodeResponse == 200 &&
                                eotc.PwResponseStatus.ToUpper() == PaymentWorkflowStatus.PENDING_CONFIRMATION.ToString() &&
                                eotc.PwResponseCode == "200" &&
                                !eotc.ConfirmDeferred &&
                                !eotc.CancelDeferred &&
                                eotc.OrderUuid == orderUuid &&
                                eotc.CognitoUserId == cognitoUserId
                                select new DeferredPaymentPendingModel
                                {
                                    MaasAppId = t.MaasAppId,
                                    ModuleName = t.ModuleName,
                                    Amount = Convert.ToDecimal(t.Amount),
                                    TransactionId = eotc.PwResponseTransactionId,
                                    PwCustomerCardId = eotc.PwCustomerCardId

                                }).FirstOrDefaultAsync();

            return result;
        }

        //Lista con cancelacion erronea 
        public async Task<List<DeferredCancelRetryModel>> RetrieveListToRetryCancel(DateTime minCreateDate, DateTime maxCreateDate)
        {

            var results = await (from deferredTransaction in this._applicationContext.PWDeferredTransaction
                                 join order in this._applicationContext.PWOrderTcClient
                                      on deferredTransaction.PwResponseTransactionId equals order.Reference
                                 join moduleCard in this._applicationContext.ModulePaymentMethodCard
                                      on deferredTransaction.ModuleName equals moduleCard.ModuleName
                                 where deferredTransaction.Status.Contains(PaymentWorkflowStatus.ERROR_CANCELED.ToString()) &&
                                            deferredTransaction.CreateDate.Date >= minCreateDate &&
                                            deferredTransaction.CreateDate <= maxCreateDate &&
                                            deferredTransaction.DirectCancel &&
                                            moduleCard.OnlyCredit
                                 select new DeferredCancelRetryModel
                                 {
                                     CognitoUserId = deferredTransaction.CognitoUserId,
                                     MaasAppId = deferredTransaction.MaasAppId,
                                     TransactionId = deferredTransaction.PwResponseTransactionId,
                                     OrderUuid = order.PwResponseUuid,
                                     DirectCancel = deferredTransaction.DirectCancel,
                                     DeferredAmount = deferredTransaction.DeferredAmount,
                                     DeferredAmountFinal = deferredTransaction.DeferredAmountFinal,
                                     DeferredAmountDebit = deferredTransaction.DeferredAmountDebit,
                                     DeferredAmountDifference = deferredTransaction.DeferredAmountDifference,
                                     ModuleName = deferredTransaction.ModuleName,

                                 }).ToListAsync();
            return results;
        }


        //Lista para recobro
        public async Task<List<DeferredRecoveryModel>> RetrieveListToRecovery(DateTime minCreateDate, DateTime maxCreateDate)
        {

            var results = await (from deferredTransaction in this._applicationContext.PWDeferredTransaction
                                 join order in this._applicationContext.PWOrderTcClient
                                      on deferredTransaction.PwResponseTransactionId equals order.Reference
                                 join moduleCard in this._applicationContext.ModulePaymentMethodCard
                                      on deferredTransaction.ModuleName equals moduleCard.ModuleName
                                 where deferredTransaction.Status.Contains("ERROR") &&
                                            deferredTransaction.CreateDate.Date >= minCreateDate &&
                                            deferredTransaction.CreateDate <= maxCreateDate &&
                                            !deferredTransaction.DirectCancel &&
                                            moduleCard.OnlyCredit
                                 select new DeferredRecoveryModel
                                 {
                                     CognitoUserId = deferredTransaction.CognitoUserId,
                                     MaasAppId = deferredTransaction.MaasAppId,
                                     TransactionId = deferredTransaction.PwResponseTransactionId,
                                     OrderUuid = order.PwResponseUuid,
                                     DirectCancel = deferredTransaction.DirectCancel,
                                     DeferredAmount = deferredTransaction.DeferredAmount,
                                     DeferredAmountFinal = deferredTransaction.DeferredAmountFinal,
                                     DeferredAmountDebit = deferredTransaction.DeferredAmountDebit,
                                     DeferredAmountDifference = deferredTransaction.DeferredAmountDifference,
                                     ModuleName = deferredTransaction.ModuleName,

                                 }).ToListAsync();
            return results;
        }
    }
}
