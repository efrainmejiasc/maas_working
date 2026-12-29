namespace Vettica.Maas.App.PWPaymentsCard.Common.Application
{
    public enum PaymentWorkflowStatus
    {
        //Campo Status Tabla PwDeferredTransaction
        START_CREATE,
        CREATED,
        PENDING_CONFIRMATION,
        START_CONFIRM,
        CONFIRMED,
        ERROR_CONFIRMED,
        CONFIRMED_RECOVERY,
        START_CANCEL,
        CANCELED,
        ERROR_CANCELED,
        INPROCCESS,
        REFUSED,

        CREATE_ORDER,
        EXECUTE_ORDER,
        ERROR_CREATE_ORDER,
        ERROR_EXECUTE_ORDER,
        ERROR_CREATE_TRANSACTION,
        ERROR_RECOVERY,
        CANCELED_TASK,

        CONFIRMED_REQUEST_CLIENT,
        CANCELED_REQUEST_CLIENT,


        //Estados en ejecucion de las transacciones DEFERRED cancel/cofirm
        SUCCESS,
        OVER_DEFERRED_PAYMENT,
        UNDER_DEFERRED_PAYMENT,
        PAID_TASK_NUM_MINUTES,
        PAID_TASK_NUM_DAYS,
        PAID_TASK_NUM_MINUTES_RETRY,
        CANCEL,
        CREDITO,
        DEFERRED_TRANSACTION,
        COMPLEMENTARY_DEFERRED
    }
}
