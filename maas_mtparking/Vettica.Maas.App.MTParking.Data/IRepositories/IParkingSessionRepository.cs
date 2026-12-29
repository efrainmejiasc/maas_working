using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Data.Models;

namespace Vettica.Maas.App.MTParking.Data.IRepositories
{
    public interface IParkingSessionRepository
    {
        Task<List<InfoSessionsJoinModel>> InfoSessionToAccountingInvoicePaymentRequestAsync(int restrictionDays);
        Task<InfoSendNotificationPaymentModel> InfoSendNotificationPaymentRequestAsync(string maasAppId);
    }
}
