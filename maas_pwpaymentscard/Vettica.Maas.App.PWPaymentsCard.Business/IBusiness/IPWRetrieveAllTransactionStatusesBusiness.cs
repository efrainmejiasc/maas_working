using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;


namespace Vettica.Maas.App.PWPaymentsCard.Business.IBusiness
{
    public interface IPWRetrieveAllTransactionStatusesBusiness
    {
        Task<PWRetrieveAllTransactionStatusesResponseDto> RetrieveAllTransactionStatusesBusinessAsync();
    }
}
