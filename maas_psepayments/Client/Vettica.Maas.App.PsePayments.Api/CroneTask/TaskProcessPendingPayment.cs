using Quartz;
using Vettica.Maas.App.PsePayments.Core.Interfaces;

namespace Vettica.Maas.App.PsePayments.Api.CroneTask
{
    public class TaskProcessPendingPayment : IJob
    {
        private readonly IPWProcessPaymentsPendingBusiness _pwProcessPaymentsPendingBusiness;

        public TaskProcessPendingPayment(IPWProcessPaymentsPendingBusiness pwProcessPaymentsPendingBusiness)
        {
            this._pwProcessPaymentsPendingBusiness = pwProcessPaymentsPendingBusiness;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            await _pwProcessPaymentsPendingBusiness.ProcessPendingPaymentsAsync();
        }

    }
}
