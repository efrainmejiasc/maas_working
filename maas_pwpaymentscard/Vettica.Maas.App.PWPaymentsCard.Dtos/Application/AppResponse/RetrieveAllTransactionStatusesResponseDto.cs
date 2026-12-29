using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;


namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    public class RetrieveAllTransactionStatusesResponseDto : CommonPropertyResponseDto
    {
        public List<RetrieveAllTransactionStatusesResponseApp> data { get; set; }
    }

    public class RetrieveAllTransactionStatusesResponseApp
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
    }

}
