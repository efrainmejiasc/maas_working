using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response
{
    public class BankCoRSIRenewResponseDto : CommonPropertyResponseDto
    {
        public MetaRSIRenewResponse meta { get; set; }
        public DataRSIRenewResponse data { get; set; }
    }

    public class CustomerRSIRenewResponse
    {
        public RelationshipRSIRenewResponse relationship { get; set; }
    }

    public class DataRSIRenewResponse
    {
        public CustomerRSIRenewResponse customer { get; set; }
    }

    public class MetaRSIRenewResponse
    {
        public string _messageId { get; set; }
        public DateTime _requestDateTime { get; set; }
        public string _applicationId { get; set; }
    }

    public class RelationshipRSIRenewResponse
    {
        public string relationshipId { get; set; }
    }

}
