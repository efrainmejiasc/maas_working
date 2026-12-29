using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request
{
    public class PWBinCardTypeRequestDto
    {
        public int bin { get; set; }
        public int terminalId { get; set; }
    }
}
