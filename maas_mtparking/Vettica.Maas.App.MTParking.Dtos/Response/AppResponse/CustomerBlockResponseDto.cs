using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Vettica.Maas.App.MTParking.Dtos.Response.AppResponse
{
    public class CustomerBlockResponseDto : CommonPropertyResponseDto
    {
        public CustomerBlockResponse data {get;set;}
}

    public class CustomerBlockResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
    }
}
