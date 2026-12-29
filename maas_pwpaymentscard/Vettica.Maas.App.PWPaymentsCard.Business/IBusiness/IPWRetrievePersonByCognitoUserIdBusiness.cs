using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.IBusiness
{
    public interface IPWRetrievePersonByCognitoUserIdBusiness
    {
        Task<RetrievePersonByCognitoResponseDto> RetrievePersonByCognitoUserIdAsync(string cognitoUserId);
    }
}
