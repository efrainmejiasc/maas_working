using Vettica.Maas.App.PWPaymentsCard.Data.Models;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Data.IRepositories
{
    public interface ITaskRecoveryPaymentRepository
    {
        Task<List<DeferredRecoveryModel>> RetrieveListToRecovery(DateTime minCreateDate, DateTime maxCreateDate);
        Task<PWTransaction> RetrievePWTransactionAsync(string pwResponseTransactionId);
        Task<PWDeferredTransaction> RetrievePWDeferredTransactionAsync(int pwDeferredTransactionId);
        Task<DeferredPaymentPendingModel> RetrieveDeferredPaymentPendingAsync(string cognitoUserId, string orderUuid);
        Task<List<DeferredCancelRetryModel>> RetrieveListToRetryCancel(DateTime minCreateDate, DateTime maxCreateDate);
        Task<List<PWCustomerCardResponse>> GetListModuleCardClientAsync(List<string> cognitosUserIds, string? cardType = null);
    }
}
