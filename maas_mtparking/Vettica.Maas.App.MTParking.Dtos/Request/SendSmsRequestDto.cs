using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Dtos.Request
{
    public class SendSmsRequestDto 
    {
        public string carPlate { get; set; }
        public string parkingName { get; set; }

    }
}
