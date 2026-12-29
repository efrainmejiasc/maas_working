using Vettica.Maas.App.PWPaymentsCard.Data.Models;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskPaymentsDeferred.IApplication
{
    public interface ITaskRecoveryPaymentHelper
    {
        Task<List<ModulePaymentMethodCard>> RetrieveModulePaymentMethodCardCredit();
        Task<List<PWDeferredTransaction>> RetrievePwDeferredTransactionDirectCancel(DateTime minCreateDate,
                                                                                    DateTime maxCreateDate,
                                                                                    List<string> lstModuleName);
        Task<List<PWDeferredTransaction>> RetrievePwDeferredTransactionRecovery(DateTime minCreateDate,
                                                                                DateTime maxCreateDate,
                                                                                List<string> lstModuleName,
                                                                                DateTime minAgeForToday);

        Task<List<PWCustomerCardResponse>> RetrieveCustomerCards(List<PWDeferredTransaction> transactions, string typeCard = "c");

        Task<PWDeferredTransaction> TryCancelDeferredTransactionAsync(PWDeferredTransaction item,
                                                                       List<PWDeferredTransaction> listPWDeferredTransaction);

        Task<PWDeferredTransaction> ProcessDeferredTransactionAsync(PWDeferredTransaction pwRecoveryDeferredTransaction,
                                                                    List<PWCustomerCardResponse> customerCards);

        PaymentOperationRequestDto GeneratorOperationPaymentRequest(PWDeferredTransaction item,
                                                                    int pwCustomerCardId,
                                                                    decimal amountDebit);

        PWDeferredTransaction GeneratorPWDeferredTransaction(string cognitoUserId,
                                                             string maasAppId,
                                                             string maasAppIdParent,
                                                             decimal deferredAmount,
                                                             decimal deferredAmountFinal,
                                                             decimal deferredAmountDebit,
                                                             decimal deferredAmountDiference,
                                                             string status,
                                                             bool statusok,
                                                             bool confirm,
                                                             bool cancel,
                                                             DateTime createDate,
                                                             DateTime confirmationDate,
                                                             int pwCustomerCardId,
                                                             string moduleName,
                                                             string pwResponseTransactionId,
                                                             string parentPwTransactionId,
                                                             bool directCancel,
                                                             string order_uuid);

        Task RestartCustomerBlock(PWDeferredTransaction pwDeferredTransaction);
        Task<PWDeferredTransaction> InsertNewPWDeferredTransactionPendingRecoveryAsyn(PWDeferredTransaction item);

    }
}
