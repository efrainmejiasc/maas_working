using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;

namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface ICreatePaymentNotificationBusiness
    {
        Task CreateNotificationPaymentToMitte(SessionEndedNotificationRequestDto model,
                                              MTParkingEndedSession sessionEndedNotification,
                                              string cognitoUserId,
                                              string maasAppId,
                                              decimal amount,
                                              decimal surchargeAmount,
                                              string customerId);
    }
}
