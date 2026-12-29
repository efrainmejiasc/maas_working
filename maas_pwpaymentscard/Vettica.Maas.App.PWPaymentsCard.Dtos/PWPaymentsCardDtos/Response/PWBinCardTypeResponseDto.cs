using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response
{
    public class PWBinCardTypeResponseDto : CommonPropertyResponseDto
    {
        public BinCardTypeResponse data { get; set; }
    }

    public class BinCardTypeResponse
    {
        public int bin { get; set; }
        public string tipo_producto { get; set; }
    }
}
