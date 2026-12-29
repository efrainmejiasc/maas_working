namespace Vettica.Maas.App.MTParking.Dtos.Response.AppResponse
{
    public class RetrieveParkingCustomerServiceEndedLastAppResponseDto : CommonPropertyResponseDto
    {
        public bool IsBlocked { get; set; }
        public List<RetrieveParkingCustomerServiceEndedLastResponse> data { get; set; }
    }
    public class RetrieveParkingCustomerServiceEndedLastResponse
    {
        public string SessionId { get; set; }
        public string PlaceId { get; set; }
        public string PlaceName { get; set; }
        public string CredentialType { get; set; }
        public string LocalIdentifier { get; set; }
        public DateTime? ActualStart { get; set; } // Create
        public DateTime? CreateDate { get; set; } // Create
        public bool EndedSession { get; set; } // Create - indica notificacion de salida 

        public DateTime? ActualEnd { get; set; } //Ended
        public decimal? AmountPaid { get; set; } //Ended
        public decimal? AmountDue { get; set; } //Ended
        public bool AssumedExit { get; set; } //Ended
        public string PaymentStatus { get; set; } //Ended
        public string MaasAppId { get; set; } //Ended
        public DateTime? EndedDate { get; set; } //Ended
        public DateTime? PaymentDate { get; set; } //Ended

        public string EnlapsedTime { get; set; }
        public decimal BasicAmount { get; set; }
        public decimal SurchargeAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AmountPending { get; set; }
        public decimal AmountMinute { get; set; }


        public string CardLastFourNumber { get; set; }
        public string CardBrand { get; set; }

        public string CustomerName { get; set; }
        public string Ally { get; set; }

        public string? QuoteId { get; set; }

        //public string ExternalId { get; set; } // OnDemandQuote
        //public DateTime? StartTime { get; set; } // OnDemandQuote
        //public DateTime? EndTime { get; set; } // OnDemandQuote
        //public string PaymentType { get; set; } // OnDemandQuote

    }
}
