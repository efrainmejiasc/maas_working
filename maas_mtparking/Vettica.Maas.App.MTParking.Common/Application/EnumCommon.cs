using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Common.Application
{
    public class EnumCommon
    {
        public enum SessionWorkFlow
        {
            SUCCESS,
            PENDING,
            CONFIRMED,
            CANCELED,
            ERROR,
            PENDING_RECOVERY,
            PENDING_CONFIRMATION,
            PAID_AUTOMATIC_ACCESS,
            PAID_REQUEST_CLIENT,
            PAID_TASK_MINUTES,
            PAID_TASK_DAYS,

            ERROR_RECOVERY,




            PAID,
            NOT_REQUIRED,
        }
   
    }
}
