using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class CreateCustomerFavoritePlaceRequestDto
    {
        [Required]
        public string CognitoUserId { get; set; }

        [Required]
        public string PlaceName { get; set; }

        [Required]
        public string PlaceAddress { get; set; }

        public string? PlaceImagePath { get; set; }

        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }

    }
}
