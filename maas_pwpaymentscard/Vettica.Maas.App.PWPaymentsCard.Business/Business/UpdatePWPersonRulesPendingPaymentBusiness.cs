using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class UpdatePWPersonRulesPendingPaymentBusiness : IUpdatePWPersonRulesPendingPaymentBusiness
    {
        private readonly IAplicationRepository _aplicationRepository;
        public UpdatePWPersonRulesPendingPaymentBusiness(IAplicationRepository aplicationRepository)
        {
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<PWPerson> UpdatePWPersonRulesPendingPaymentAsync(PWPerson model)
        {
            return await this._aplicationRepository.UpdateEntityNotTrackingAsync(model);
        }

        public async Task<PWPerson> UpdatePWPersonRulesPendingPaymentAsync(string cognitoUserId, bool updateRules)
        {
            var model = await this._aplicationRepository.GetFirstOrDefaultAsync<PWPerson>(x => x.CognitoUserId == cognitoUserId);
            if (model != null)
            {
                model.RuleAddCardCasePendingPending = updateRules;
                return await this._aplicationRepository.UpdateEntityNotTrackingAsync(model);
            }

            return model;
        }
    }
}