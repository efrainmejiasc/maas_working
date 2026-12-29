using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class RetrieveLocationByProductFilterRequestDto : CommonPropertyRequestDto
    {
        [JsonIgnore]
        public string accessId { get; set; }
        public string input { get; set; }
        public string products { get; set; }
        public string maxNo { get; set; }
        public string type { get; set; }
        public string r { get; set; }
    }
}
