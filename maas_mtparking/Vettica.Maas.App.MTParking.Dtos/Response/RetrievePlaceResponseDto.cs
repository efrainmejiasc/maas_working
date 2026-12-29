namespace Vettica.Maas.App.MTParking.Dtos.Response
{
    public class RetrievePlaceResponseDto : CommonPropertyResponseDto
    {
        //public List<RetrievePlaceResponse> data { get; set; }

        public RetrievePlaceResponse data { get; set; }
    }

    public class RetrievePlaceResponse
    {
        public List<Datum> data { get; set; }
        public int totalPages { get; set; }
    }

    public class Address
    {
        public string addressId { get; set; }
        public string addressLine1 { get; set; }
        public object addressLine2 { get; set; }
        public string postalCode { get; set; }
        public string province { get; set; }
        public string city { get; set; }
        public string countryCode { get; set; }
        public double latitude { get; set; }
        public double longitude { get; set; }
        public bool isPrimary { get; set; }
    }

    public class Datum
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
        public string organizationName { get; set; }
        public List<object> placeImages { get; set; }
    }

    public class DayWeek
    {
        public string dayWeekId { get; set; }
        public string applicableDay { get; set; }
        public string periodId { get; set; }
        public List<TimePeriodOfDay> timePeriodOfDay { get; set; }
    }

    public class Period
    {
        public string periodId { get; set; }
        public DateTime startOfPeriod { get; set; }
        public object endOfPeriod { get; set; }
        public string periodName { get; set; }
        public string placeId { get; set; }
        public string type { get; set; }
        public List<DayWeek> dayWeek { get; set; }
    }

    public class PlaceFunctionality
    {
        public string placeFunctionalityId { get; set; }
        public string name { get; set; }
        public string subject { get; set; }
        public string internalCode { get; set; }
        public bool assignableChannel { get; set; }
    }



    public class ServiceType
    {
        public string serviceTypeId { get; set; }
        public string name { get; set; }
    }

    public class TimePeriodOfDay
    {
        public string timePeriodOfDayId { get; set; }
        public int startTimeOfPeriod { get; set; }
        public int endTimeOfPeriod { get; set; }
        public string dayWeekId { get; set; }
    }

    public class VehicleType
    {
        public string vehicleTypeId { get; set; }
        public string name { get; set; }
    }


    //public class RetrievePlaceResponse 
    //{
    //    public string placeId { get; set; }
    //    public string name { get; set; }
    //    public string description { get; set; }
    //    public string timezone { get; set; }
    //    public int spacesTotal { get; set; }
    //    public List<AddressRetrievePlaceResponse> addresses { get; set; }
    //    public List<PeriodRetrievePlaceResponse> periods { get; set; }
    //    public List<ServiceTypeRetrievePlaceResponse> serviceType { get; set; }
    //    public List<VehicleTypeRetrievePlaceResponse> vehicleType { get; set; }
    //}
    //public class AddressRetrievePlaceResponse
    //{
    //    public double latitude { get; set; }
    //    public double longitude { get; set; }
    //    public string addressLine1 { get; set; }
    //    public string addressLine2 { get; set; }
    //    public string city { get; set; }
    //    public string postalCode { get; set; }
    //    public string province { get; set; }
    //    public string country { get; set; }
    //    public bool isPrimary { get; set; }
    //}

    //public class DayWeekRetrievePlaceResponse
    //{
    //    public string applicableDay { get; set; }
    //    public List<TimePeriodOfDayRetrievePlaceResponse> timePeriodOfDay { get; set; }
    //}

    //public class PeriodRetrievePlaceResponse
    //{
    //    public string startOfPeriod { get; set; }
    //    public object endOfPeriod { get; set; }
    //    public string periodName { get; set; }
    //    public string type { get; set; }
    //    public List<DayWeekRetrievePlaceResponse> dayWeek { get; set; }
    //}

    //public class ServiceTypeRetrievePlaceResponse
    //{
    //    public string serviceTypeId { get; set; }
    //    public string name { get; set; }
    //}

    //public class TimePeriodOfDayRetrievePlaceResponse
    //{
    //    public string timePeriodOfDayId { get; set; }
    //    public int startTimeOfPeriod { get; set; }
    //    public int endTimeOfPeriod { get; set; }
    //}

    //public class VehicleTypeRetrievePlaceResponse
    //{
    //    public string vehicleTypeId { get; set; }
    //    public string name { get; set; }
    //}

}

