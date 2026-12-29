using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.IBusiness
{
    public interface IPWUpdateDefaultCardBusiness
    {
        Task<UpdateDefaultCardResponseDto> UpdateDefaultCardBusinessAsync(UpdateDefaultCardRequestDto model);
    }
}
