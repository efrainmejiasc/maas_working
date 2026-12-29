namespace Vettica.Maas.App.MTParking.Dtos.Response.AppResponse
{
    public class RetrieveCustomerWithSession
    {
        public int MTParkingCustomerId { get; set; }
        public string SessionId { get; set; }
        public string PlaceId { get; set; }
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

        public string CognitoUserId { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public string CustomerName { get; set; }
    }
}
