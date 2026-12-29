using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.IBusiness
{
    public interface IPWCardVerificationPayBusiness
    {
        Task<CardVerificationPayResponseDto> CardVerificationPayBusinessAsync(CardVerificationPayRequestDto model);
    }
}
