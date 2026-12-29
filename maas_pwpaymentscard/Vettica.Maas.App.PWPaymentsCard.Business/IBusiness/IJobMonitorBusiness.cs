using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PWPaymentsCard.Business.IBusiness
{
    public interface IJobMonitorBusiness
    {
        bool IsWindowBeforeTwoMinutes();
        bool IsDeferredValid(DateTime fechaCreacion, string brand);
        Task<bool> IsJobRunningAsync(string jobName);

    }
}
