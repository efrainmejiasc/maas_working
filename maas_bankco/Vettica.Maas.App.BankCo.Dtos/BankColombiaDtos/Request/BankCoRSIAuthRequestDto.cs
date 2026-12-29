using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request
{
    public class BankCoRSIAuthRequestDto
    {
        public DataRSIAuthRequest data { get; set; }
    }
    public class DataRSIAuthRequest
    {
        public CustomerRSIAuthRequest customer { get; set; }
    }

    public class CustomerRSIAuthRequest
    {
        public IdentificationRSIAuthRequest identification { get; set; }
    }

    public class IdentificationRSIAuthRequest
    {
        public string type { get; set; }
        public string number { get; set; }
        public string relationshipId { get; set; }
    }
}
