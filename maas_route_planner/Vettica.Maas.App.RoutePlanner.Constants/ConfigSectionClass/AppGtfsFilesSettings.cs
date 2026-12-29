using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass
{
    public class AppGtfsFilesSettings
    {
        public string  basePath { get; set; }
        public string  agencyFile { get; set; }
        public string  routesFile { get; set; }
        public string  stopsFile { get; set; }
    }
}
