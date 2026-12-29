using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class DeleteCustomerFavoritePlaceRequestDto
    {
        [Required]
        public int RPCustomerFavoritePlaceId { get; set; }
    }
}
