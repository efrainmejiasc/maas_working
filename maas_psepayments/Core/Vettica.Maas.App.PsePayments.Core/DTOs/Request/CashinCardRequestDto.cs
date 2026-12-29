using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.DTOs.Request
{
    public class CashinCardRequestDto
    {

        [Required]
        public string card { get; set; }
        [Required]
        public int rechargeValue { get; set; }
        [Required]
        public int costRechargeValue { get; set; }
        [Required]
        public string clientEmail { get; set; }
        [Required]
        public string clientId { get; set; }
        [Required]
        public string clientName { get; set; }
        [Required]
        public string clientLastName { get; set; }
        [Required]
        public string clientPhone { get; set; }
        [Required]
        public string verificationCode { get; set; }

        public string fromEntity { get; set; }

        public int forma_pago_code { get; set; }
        public string? CognitoUserId { get; set; }
    }
}

