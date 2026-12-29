using Newtonsoft.Json;
using Vettica.Maas.App.PWPaymentsCard.Business.Models;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;

namespace Vettica.Maas.App.PWPaymentsCard.Common.Application
{
    public static class SetCommonClass
    {
        public static CustomerBlockRequestDto SetCustomerBlockRequest(long userId, bool globalBlock, string reason, string module)
        {
            return new CustomerBlockRequestDto
            {
                allBlocked = globalBlock,
                reason = reason,
                userId = userId,
                paymentMethod = module
            };

        }
    }
}
