using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse
{
    public class CustomerBlockResponseDto : CommonPropertyResponseDto
    {
        public CustomerBlockResponse data { get; set; }
    }

    public class CustomerBlockResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
    }
}
