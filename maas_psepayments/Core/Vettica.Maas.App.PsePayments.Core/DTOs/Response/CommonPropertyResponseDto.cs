using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.DTOs.Response
{
    public class CommonPropertyResponseDto
    {
        public bool statusRequest { get; set; }
        public int httpCode { get; set; }
        public string httpMessage { get; set; }
        public string moreInformation { get; set; }

        [JsonIgnore]
        public string objJson { get; set; }
    }
}
