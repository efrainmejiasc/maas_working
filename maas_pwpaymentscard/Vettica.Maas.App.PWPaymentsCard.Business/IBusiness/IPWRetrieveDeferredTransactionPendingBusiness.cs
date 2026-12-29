using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.IBusiness
{
    public interface IPWRetrieveDeferredTransactionPendingBusiness
    {
        Task<RetrieveDeferredTransactionPendingResponseDto> PWRetrieveDeferredTransactionPending(string cognitoUserId, long userMaasAppId);
    }
}
