using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.IBusiness
{
    public interface IPWRetrieveCardClientBusiness
    {
        Task<RetrieveCardClientModuleResponseDto> RetrieveCardClientAsync(string cognitoUserId, string cardType = "");
    }
}
