using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

namespace Vettica.Maas.App.PWPaymentsCard.Business.IBusiness
{
    public interface IUpdatePWPersonRulesPendingPaymentBusiness
    {
        Task<PWPerson> UpdatePWPersonRulesPendingPaymentAsync(PWPerson model);
        Task<PWPerson> UpdatePWPersonRulesPendingPaymentAsync(string cognitoUserId, bool updateRules);
    }
}
