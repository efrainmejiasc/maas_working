using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWTokenizationRuleValidatorBusiness : IPWTokenizationRuleValidatorBusiness
    {
        private readonly EnvironmentVariables _environmentVariables;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly BackGroundWorkerBusiness _backGroundWorkerBusiness;
        private readonly IPWTokenizeCustomerCardBusiness _pwTokenizeCustomerCardBusiness;
        private readonly IPWTokenize_Customer_CardBusiness _pwTokenize_Customer_CardBusiness;

        public PWTokenizationRuleValidatorBusiness(EnvironmentVariables environmentVariables,
                                                   IAplicationRepository aplicationRepository,
                                                   BackGroundWorkerBusiness backGroundWorkerBusiness,
                                                   IPWTokenizeCustomerCardBusiness pwTokenizeCustomerCardBusiness,
                                                   IPWTokenize_Customer_CardBusiness pwTokenize_Customer_CardBusiness)
        {
            this._environmentVariables = environmentVariables;
            this._aplicationRepository = aplicationRepository;
            this._backGroundWorkerBusiness = backGroundWorkerBusiness;
            this._pwTokenizeCustomerCardBusiness = pwTokenizeCustomerCardBusiness;
            this._pwTokenize_Customer_CardBusiness = pwTokenize_Customer_CardBusiness;
        }

        public async Task<PWTokenizeCustomerCardResponseDto> TokenizeCustomerCardBusinessAsync(TokenizeCustomerCardRequestDto model)
        {
            var pwPerson = await this.RetrievePWPersonAsync(model.cognitoUserId);
            if (pwPerson == null)
                return SetNotTokenize(404, false, "No se encontró el usuario en PWCustomerCard.");

            var customerCards = await this.RetrievePWCustomerCardAsync(model.cognitoUserId);
            var deferredTransactionsPendings = await this.GetDeferredTransactionPending(model.cognitoUserId);

            if (deferredTransactionsPendings.Count > 0 &&
                pwPerson.RuleAddCardCasePendingPending &&
                customerCards.Count >= this._environmentVariables.NumRestrictionTotalTDC)
            {
                var response = await this._pwTokenizeCustomerCardBusiness.TokenizeCustomerCardBusinessAsync(model);

                if (response.httpCode >= 200 && response.httpCode <= 299 && response.statusRequest)
                    this.UpdatePWPersonRulesPendingPaymentAsync(pwPerson);

                return response;
            }
            else
                return await this._pwTokenize_Customer_CardBusiness.TokenizeCustomerCardBusinessAsync(model);

        }

        private async Task<PWPerson> RetrievePWPersonAsync(string cognitoUserId)
        {

            Expression<Func<PWPerson, bool>> et = e => e.CognitoUserId == cognitoUserId && e.Enabled;
            var objPerson = await _aplicationRepository.GetFirstOrDefaultAsync(et);

            return objPerson;
        }

        private async Task<List<PWCustomerCard>> RetrievePWCustomerCardAsync(string cognitoUserId)
        {

            Expression<Func<PWCustomerCard, bool>> et = e => e.CognitoUserId == cognitoUserId && e.Enabled && e.CardType == "Credito";
            var customerCard = await _aplicationRepository.GetToListAsync(et);

            return customerCard;
        }

        private async Task<List<PWDeferredTransaction>> GetDeferredTransactionPending(string cognitoUserId)
        {
            Expression<Func<PWDeferredTransaction, bool>> query = x =>
                x.CognitoUserId == cognitoUserId &&
                !x.DirectCancel &&
                (
                    // CASO 1: Si NO tiene Parent, forzamos que sea ERROR
                    (string.IsNullOrEmpty(x.MaasAppIdParent) && x.Status.Contains("ERROR_CONFIRMED")) ||

                    // CASO 2: Si SÍ tiene Parent, permitimos los estados específicos
                    (!string.IsNullOrEmpty(x.MaasAppIdParent) &&
                        (x.Status.Contains("REFUSED") ||
                         x.Status.Contains("ERROR_CANCELED") ||
                         x.Status.Contains("ERROR_CONFIRMED") ||
                         x.Status.Contains("ERROR_CREATE_TRANSACTION") ||
                         x.Status.Contains("ERROR_CREATE_ORDER") ||
                         x.Status.Contains("ERROR_EXECUTE_ORDER")
                         ))
                );

            var lst = await _aplicationRepository.GetToListAsync(query);

            return (lst ?? new List<PWDeferredTransaction>())
                .OrderBy(x => x.CreateDate)
                .ToList();
        }

        private void UpdatePWPersonRulesPendingPaymentAsync(PWPerson model)
        {
            this._backGroundWorkerBusiness.TaskBackGroundWorker(async scopedProvider =>
            {
                model.RuleAddCardCasePendingPending = false;
                var pwPerson = scopedProvider.GetRequiredService<IUpdatePWPersonRulesPendingPaymentBusiness>();
                await pwPerson.UpdatePWPersonRulesPendingPaymentAsync(model);
            });
        }

        private PWTokenizeCustomerCardResponseDto SetNotTokenize(int httpCode,
                                                                 bool statusRequest,
                                                                 string moreInformation)
        {
            var tokenizeResponse = new PWTokenizeCustomerCardResponseDto()
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation
            };

            return tokenizeResponse;
        }
    }
}
