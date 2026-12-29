namespace Vettica.Maas.App.MTParking.Dtos.Response
{
    public class RetrievePlaceByIdResponseDto : CommonPropertyResponseDto
    {
        //public RetrievePlaceResponse data { get; set; }
        public RetrievePlaceByIdResponse data { get; set; }
    }

    public class RetrievePlaceByIdResponse
    {
        public string placeId { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string timezone { get; set; }
        public int? spacesTotal { get; set; }
        public string organizationId { get; set; }
        public List<Address> addresses { get; set; }
        public List<Period> period { get; set; }
        public List<ServiceType> serviceType { get; set; }
        public List<VehicleType> vehicleType { get; set; }
        public List<PlaceFunctionality> placeFunctionalities { get; set; }
        public List<object> geographicalArea { get; set; }
        public List<object> placeImages { get; set; }
    }
}
