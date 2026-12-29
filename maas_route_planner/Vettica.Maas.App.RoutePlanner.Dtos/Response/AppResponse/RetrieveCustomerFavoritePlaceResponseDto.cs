using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse
{
    public class RetrieveCustomerFavoritePlaceResponseDto : CommonPropertyResponseDto
    {
        public List<RetrieveCustomerFavoritePlaceResponse> data { get; set; }
    }

    public class RetrieveCustomerFavoritePlaceResponse
    {
        public int RPCustomerFavoritePlaceId { get; set; }
        public string CognitoUserId { get; set; }
        public string PlaceName { get; set; }
        public string PlaceAddress { get; set; }
        public string? PlaceImagePath { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime CreateDate { get; set; }
        public int? RpClientId { get; set; }
    }
}
