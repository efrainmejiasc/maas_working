namespace Vettica.Maas.App.MTParking.Dtos.Response.AppResponse
{
    public class PWExecuteOnDemandQuotePaymentCustomerResponseAppDto : CommonPropertyResponseDto
    {
        public List<PWExecuteOnDemandQuotePaymentCustomerResponse> data { get; set; }
    }

    public class PWExecuteOnDemandQuotePaymentCustomerResponse
    {
        public string SessionId { get; set; }
        public string PlaceId { get; set; }
        public string CredentialType { get; set; }
        public string LocalIdentifier { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }

        public string MaasAppId { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime PaymentDate { get; set; }

        public decimal? AmountPaid { get; set; }
        public decimal? AmountDue { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal SurchargeAmount { get; set; }
        public string EnlapsedTime { get; set; }

        public decimal BasicAmount { get; set; }
        public decimal AmountMinute { get; set; }

        public string CardLastFourNumber { get; set; }
        public string CardBrand { get; set; }
    }
}
