using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.DTOs.Response
{
    public class CashInCardResponseDto
    {
        public string TransationId { get; set; } = null!;
        public DateTime TransationDate { get; set; }
        public int codeResponseHttp { get; set; }
    }
}
