using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Business.IBusiness
{
    public interface IPWDisableCardBusiness
    {
        Task<PWDisableCardResponseDto> DisableCardBusinessAsync(string idCard, string cognitoUserId);
    }
}
