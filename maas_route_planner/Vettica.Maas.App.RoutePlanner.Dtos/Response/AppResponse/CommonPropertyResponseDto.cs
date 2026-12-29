using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse
{
    public class CommonPropertyResponseDto
    {
        public int httpCode { get; set; }
        public bool statusRequest { get; set; }
        public string moreInformation { get; set; }

        public DateTime dateResponse { get; set; } = DateTime.Now;

        [JsonIgnore]
        public string objJson { get; set; }
    }
}
