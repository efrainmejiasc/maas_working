using System.Text.Json.Serialization;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request
{
    public class PWCreateDeferredOrderRequestDto
    {
        public string amount { get; set; }
        public string url_ok { get; set; }
        public string url_ko { get; set; }
        public string description { get; set; }
        public string reference { get; set; }
        public string dynamic_descriptor { get; set; }

        public bool hasCardToken { get; set; }
        public string cardToken { get; set; }
        public int idPerson { get; set; }
        public string customer_ext_id { get; set; }

        [JsonIgnore]
        public string api_key { get; set; }
        [JsonIgnore]
        public string form_id { get; set; }
        [JsonIgnore]
        public int terminal_id { get; set; }
        public ExtraDataCreateOrderTcClientRequest extra_data { get; set; }




        //public string secure { get; set; } // no requerido
        //public string url_post { get; set; } // no requerido
    }
}
