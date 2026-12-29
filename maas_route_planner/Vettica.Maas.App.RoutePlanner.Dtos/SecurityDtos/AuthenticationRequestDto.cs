using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Application.SecurityDtos
{
    public class AuthenticationRequestDto
    {
        [Required]
        public string Grant_Type { get; set; }

        [Required]
        public string Scope { get; set; }

    }
}
