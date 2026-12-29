using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PWPaymentsCard.Data.Models
{
    public class DeferredCancelRetryModel
    {
        public string MaasAppId { get; set; }
        public string CognitoUserId { get; set; }
        public string TransactionId { get; set; }
        public string OrderUuid { get; set; }
        public bool DirectCancel { get; set; }

        public decimal DeferredAmount { get; set; }
        public decimal? DeferredAmountFinal { get; set; }
        public decimal? DeferredAmountDifference { get; set; }
        public decimal? DeferredAmountDebit { get; set; }
        public string ModuleName { get; set; }
    }
}
