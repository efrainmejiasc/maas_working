namespace Vettica.Maas.App.MTParking.Dtos.Response.AppResponse
{
    public class RetrieveParkingCustomerActiveServiceAppResponseDto : CommonPropertyResponseDto
    {
        public List<RetrieveParkingCustomerActiveServiceResponse> data { get; set; }
    }



    public class RetrieveParkingCustomerActiveServiceResponse
    {
        public int MTParkingCreateSessionId { get; set; }
        public string SessionId { get; set; }
        public string PlaceId { get; set; }
        public string PlaceName { get; set; }
        public DateTime? ActualStart { get; set; }
        public string CredentialType { get; set; }
        public string LocalIdentifier { get; set; }
        public DateTime CreateDate { get; set; }
        public bool EndedSession { get; set; }
        public string EnlapsedTime { get; set; }

        //public string SessionId { get; set; }
        //public string PlaceId { get; set; }
        //public string CredentialType { get; set; }
        //public string LocalIdentifier { get; set; }
        //public DateTime? ActualStart { get; set; } // Create
        //public DateTime? CreateDate { get; set; } // Create
        //public bool EndedSession { get; set; } // Create - indica notificacion de salida 

        //public DateTime? ActualEnd { get; set; } //Enden
        //public decimal? AmountPaid { get; set; } //Enden
        //public decimal? AmountDue { get; set; } //Enden
        //public bool AssumedExit { get; set; } //Enden
        //public string PaymentStatus { get; set; } //Enden


        //public string ExternalId { get; set; } // OnDemandQuote
        //public DateTime? StartTime { get; set; } // OnDemandQuote
        //public DateTime? EndTime { get; set; } // OnDemandQuote
        //public string PaymentType { get; set; } // OnDemandQuote

    }
}
