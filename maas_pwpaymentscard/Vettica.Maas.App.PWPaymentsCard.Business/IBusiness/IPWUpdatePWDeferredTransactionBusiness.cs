using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;

namespace Vettica.Maas.App.PWPaymentsCard.Business.IBusiness
{
    public interface IPWUpdatePWDeferredTransactionBusiness
    {
        Task<PWDeferredTransaction> UpdateCancelPWDeferredTransactionAsync(CancelDeferredOrderRequestDto model, string status, bool cancel);
    }
}
