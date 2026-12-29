using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Business.IBusiness
{
    public interface IPWExecuteDeferredOrderBusiness
    {
        Task<PWExecuteOrderDeferredResponseDto> ExecuteDeferredOrderBusinessAsync(ExecuteOrderTcClientRequestDto model);
    }
}
