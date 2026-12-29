using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest
{
    public class CommonPropertyRequestDto
    {
        public string format { get; } = "json";
        public string lang { get; } = "es";
    }
}
