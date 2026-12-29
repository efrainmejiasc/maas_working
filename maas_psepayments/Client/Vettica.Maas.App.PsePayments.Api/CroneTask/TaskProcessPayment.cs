using Quartz;
using Vettica.Maas.App.PsePayments.Core.Interfaces;

namespace Vettica.Maas.App.PsePayments.Api.CroneTask
{
    public class TaskProcessPayment : IJob
    {
        private readonly IPWProcessPaymentsBusiness _pwProcessPaymentsPendingBusiness;

        public TaskProcessPayment(IPWProcessPaymentsBusiness pwProcessPaymentsBusiness)
        {
            this._pwProcessPaymentsPendingBusiness = pwProcessPaymentsBusiness;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            await _pwProcessPaymentsPendingBusiness.ProcessPaymentsAsync();
        }

    }
}
