using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse
{
    public class RetrieveCustomerTripResponseDto : CommonPropertyResponseDto 
    {
  
       public List <RetrieveCustomerTripResponse> data { get; set; } 
    }

    public class RetrieveCustomerTripResponse
    {
        public int RPCustomerTripId { get; set; }
        public string CognitoUserId { get; set; }
        public string TripName { get; set; }
        public string TripAddress { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime CreateDate { get; set; }
        public int RpClientId { get; set; }
    }
}
