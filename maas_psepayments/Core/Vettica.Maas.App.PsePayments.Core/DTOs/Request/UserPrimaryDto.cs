using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.DTOs.Request
{
    public class UserPrimaryDto
    {
        [StringLength(64)]
        public string? PhoneNumber { get; set; }
        public string? FirmwareMobile { get; set; }
        [StringLength(100)]
        public string? Email { get; set; }
        //public string? IdAdvertising { get; set; }

        //[JsonIgnore]
        public string? CognitoUserId { get; set; }
    }
}
