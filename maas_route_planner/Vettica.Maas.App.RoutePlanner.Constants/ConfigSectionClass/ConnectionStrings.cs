using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass
{
    public class ConnectionStrings
    {
        public string DefaultConnection { get; set; }
        public string DefaultConnectionDocumental { get; set; }
        public string DocumentalDataBaseName { get; set; }
        public string TlsCertificatePath { get; set; }
    }
}
