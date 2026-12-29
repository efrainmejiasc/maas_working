using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.IBusiness
{
    public interface IPWPaymentBusiness
    {
        Task<PaymentOperationResponseDto> PaymentBusinessAsync(PaymentOperationRequestDto model);
    }
}
