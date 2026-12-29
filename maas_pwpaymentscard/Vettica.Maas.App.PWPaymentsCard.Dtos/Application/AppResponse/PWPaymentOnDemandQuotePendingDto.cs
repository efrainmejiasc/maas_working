using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    public class PWPaymentOnDemandQuotePendingDto : CommonPropertyResponseDto
    {
        public int MTParkingEndedSessionId { get; set; }
        public decimal Amount { get; set; }
        public string MaasAppId { get; set; }
        public string CognitoUserId { get; set; }
        public string CustomerId { get; set; }


        public string SessionId { get; set; }
        public string PlaceId { get; set; }
        public string QuoteId { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }
        public string CredentialType { get; set; }
        public string LocalIdentifier { get; set; }
        public string Currency { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal AmountDue { get; set; }
        public bool TaxIncluded { get; set; }
        public bool AssumedExit { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
