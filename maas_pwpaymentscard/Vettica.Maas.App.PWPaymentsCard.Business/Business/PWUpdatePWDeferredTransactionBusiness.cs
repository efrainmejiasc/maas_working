using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWUpdatePWDeferredTransactionBusiness : IPWUpdatePWDeferredTransactionBusiness
    {
        private readonly IAplicationRepository _aplicationRepository;
        public PWUpdatePWDeferredTransactionBusiness(IAplicationRepository aplicationRepository)
        {
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<PWDeferredTransaction> UpdateCancelPWDeferredTransactionAsync(CancelDeferredOrderRequestDto model, string status, bool cancel)
        {
            Expression<Func<PWDeferredTransaction, bool>> um = e => e.PwResponseTransactionId == model.reference;
            var pwDeferredTransaction = await _aplicationRepository.GetFirstOrDefaultAsync(um);

            if (pwDeferredTransaction == null)
                throw new InvalidOperationException("PWDeferredTransaction no encontrada");

            pwDeferredTransaction.PwResponseTransactionId = model.reference;
            pwDeferredTransaction.Status = status;
            pwDeferredTransaction.Cancel = cancel;
            pwDeferredTransaction.DeferredAmountDifference = 0;
            pwDeferredTransaction.DirectCancel = model.directCancel;


            if (status == PaymentWorkflowStatus.CANCELED.ToString())
            {
                var pwTransaction = await RetrievePWTransaction(model.reference, model.cognitoUserId);
                if (pwTransaction == null)
                    throw new InvalidOperationException("PWTransaction no encontrada");

                if (pwTransaction.Amount > pwDeferredTransaction.DeferredAmountFinal)
                    pwDeferredTransaction.DeferredAmountDifference = pwTransaction.Amount - pwDeferredTransaction.DeferredAmountFinal;
                else if (pwTransaction.Amount < pwDeferredTransaction.DeferredAmountFinal)
                    pwDeferredTransaction.DeferredAmountDifference = pwDeferredTransaction.DeferredAmountFinal - pwTransaction.Amount;

                pwDeferredTransaction.StatusOK = true;
                pwDeferredTransaction.ConfirmationDate = DateTime.Now;
            }

            return await this._aplicationRepository.UpdateEntityNotTrackingAsync(pwDeferredTransaction);
        }


        private async Task<PWTransaction> RetrievePWTransaction(string reference, string cognitoUserId)
        {
            Expression<Func<PWTransaction, bool>> tr = e => (e.PwResponseTransactionId == reference || e.ParentPwTransactionId == reference) &&
                                                             e.CognitoUserId == cognitoUserId;
            return await _aplicationRepository.GetFirstOrDefaultAsync(tr);
        }
    }
}
