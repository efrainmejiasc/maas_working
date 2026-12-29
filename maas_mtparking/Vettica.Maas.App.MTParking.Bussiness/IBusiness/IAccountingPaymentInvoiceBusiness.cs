using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;

namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface IAccountingPaymentInvoiceBusiness
    {
        Task<CommonPropertyResponseDto> AccountingPaymentInvoiceRequestDtoAsync(string cognitoUserId, string sessionId, string transactionId);
    }
}
