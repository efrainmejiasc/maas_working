namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response
{
    public class PWRetrieveAllTransactionStatusesResponseDto : CommonPropertyResponseDto
    {
        public List<RetrieveAllTransactionStatusesResponse> data { get; set; }
    }

    public class RetrieveAllTransactionStatusesResponse
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public DateTime? createdat { get; set; }
        public object updatedat { get; set; }
    }

}
