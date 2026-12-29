using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public  class RetrieveDataInformationBearerRequestDto : CommonPropertyRequestDto
    {
        [JsonIgnore]
        public string accessId { get; set; }
    }
}
