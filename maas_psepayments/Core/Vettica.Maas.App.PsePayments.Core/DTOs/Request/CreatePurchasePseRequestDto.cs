using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using JsonRequiredAttribute = System.Text.Json.Serialization.JsonRequiredAttribute;

namespace Vettica.Maas.App.PsePayments.Core.DTOs.Request
{
    public class CreatePurchasePseRequestDto
    {
        public string CardNumber { get; set; }

        public string Names { get; set; }

        public string LastNames { get; set; }

        public int IdentificationTypeId { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        public int RechargeAmount { get; set; }

        public int CostAmount { get; set; }

        public int IvaAmount { get; set; } = 0;

        public string IdentificationNumber { get; set; }

        public string CustomerIp { get; set; }

        public int ClientId { get; set; }

        public string? CognitoUserId { get; set; }


    }
}
