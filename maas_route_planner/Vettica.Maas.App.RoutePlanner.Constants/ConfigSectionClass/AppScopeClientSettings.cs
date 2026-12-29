using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass
{
    public class AppScopeClientSettings
    {
        public string BoardPolicy { get;set; }
        public string CustomerPolicy { get; set; }
        public string GisPolicy { get; set; }
        public string InformationPolicy { get; set; }
        public string LocationPolicy { get; set; }
        public string TripPolicy { get; set; }
        public string GtfsPolicy { get; set; }
    }
}
