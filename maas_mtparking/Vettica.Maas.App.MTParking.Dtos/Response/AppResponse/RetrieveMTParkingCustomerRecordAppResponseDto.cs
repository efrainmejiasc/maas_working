namespace Vettica.Maas.App.MTParking.Dtos.Response.AppResponse
{
    public class RetrieveMTParkingCustomerRecordAppResponseDto : CommonPropertyResponseDto
    {
        public int numAddPlateCars { get; set; }
        public bool isMaxCarsLimitReached { get; set; }
        public int numRestrictionAddPlateCar { get; set; }
        public List<RetrieveMTParkingCustomerRecordAppResponse> data { get; set; }
    }

    public class RetrieveMTParkingCustomerRecordAppResponse
    {
        public int MTParkingCustomerId { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public string CustomerName { get; set; }
        public string CustomerId { get; set; }
        public string ExternalId { get; set; }
        public string ChannelId { get; set; }
        public string CognitoUserId { get; set; }
        public string LocalIdentifier { get; set; }
        public string Type { get; set; }
        public bool AutoAssign { get; set; }
        public bool Enabled { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
