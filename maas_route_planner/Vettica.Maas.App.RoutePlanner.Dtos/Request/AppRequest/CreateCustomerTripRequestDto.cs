using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class CreateCustomerTripRequestDto
    {
        [Required]
        public int RPCustomerTripId { get; set; }

        [Required]
        public string CognitoUserId { get; set; }

        [Required]
        public string TripName { get; set; }

        [Required]
        public string TripAddress { get; set; }

        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }

    }
}
