using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Dtos.Response.AppResponse
{
    public class RetrieveSessionInfoResponseDto  : CommonPropertyResponseDto
    {
       public List<RetrieveSessionInfoResponse>  data { get; set; }
    }

    public class RetrieveSessionInfoResponse
    {
        public string sessionId { get; set; }
        public string placeId { get; set; }
        public string placeName { get; set; }
        public string ally { get; set; }
        public DateTime createDate { get; set; }
        public string  localIdentifier { get; set; }
        public string paymentStatus { get; set; }
        public decimal totalAmount { get; set; }
        public decimal amountBase { get; set; }
        public decimal commission { get; set; }
        public Details details { get; set; }

    }

    public class Details 
    {
        public string maasAppId { get; set; }
        public string? maasAppIdParent { get; set; }
        public int code { get; set; }
    }
}
