using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoErrorResponseDto
    {
        public MetaError meta { get; set; }
        public int status { get; set; }
        public string title { get; set; }
        public List<Error> errors { get; set; }
    }

    public class Error
    {
        public string code { get; set; }
        public string detail { get; set; }
    }

    public class MetaError
    {
        public string _messageId { get; set; }
        public DateTime _requestDateTime { get; set; }
        public string _applicationId { get; set; }
    }
}
