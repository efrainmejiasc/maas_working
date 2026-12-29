using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Business.IBusiness
{
    public interface IPWRetrieveTransactionBusiness
    {
        Task<PWRetrieveTransactionResponseDto> RetrieveTransactionBusinessAsync(string transactionId, string cognitoUserId);
    }
}
