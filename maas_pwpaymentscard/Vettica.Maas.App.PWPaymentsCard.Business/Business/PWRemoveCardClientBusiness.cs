using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWRemoveCardClientBusiness : IPWRemoveCardClientBusiness
    {
        private readonly EnvironmentVariables _environmentVariables;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly BackGroundWorkerBusiness _backGroundWorkerBusiness;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;

        public PWRemoveCardClientBusiness(EnvironmentVariables _environmentVariables,
                                          IAplicationRepository aplicationRepository,
                                          BackGroundWorkerBusiness backGroundWorkerBusiness,
                                          IAppCryptographySecurityBussiness appCryptographySecurityBussiness)
        {
            this._environmentVariables = _environmentVariables;
            this._aplicationRepository = aplicationRepository;
            this._backGroundWorkerBusiness = backGroundWorkerBusiness;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
        }


        public async Task<RemoveCardClientResponseDto> RemoveCardAsync(RemoveCardClientRequestDto model)
        {
            Expression<Func<PWCustomerCard, bool>> ex = e => e.CognitoUserId == model.cognitoUserId && e.Enabled;
            var objCustomerCards = await this._aplicationRepository.GetToListAsync(ex);
            if (objCustomerCards.Count == 0)
                return SetRemoveCardClientResponse(404, "El usuario no tiene tarjetas agregadas", false);

            var paymentsPending = await GetDeferredTransactionPending(model.cognitoUserId);

            var findCard = false;
            foreach (var card in objCustomerCards)
            {

                if (this._appCryptographySecurityBussiness.Decrypted(card.CardLastFourNumber) == model.cardLastFourNumber)
                {
                    var cardPaymentPending = paymentsPending.FirstOrDefault(p => p.PwCustomerCardId == card.PwCustomerCardId);
                    if (cardPaymentPending != null)
                        return SetRemoveCardClientResponse(422, "El usuario tiene pago pendiente para esta tarjeta", false);

                    findCard = true;
                    card.Enabled = false;
                    card.DefaultCard = false;

                    Expression<Func<ModulePaymentMethodUserCard, bool>> ez = e => e.CognitoUserId == model.cognitoUserId &&
                                                                                  e.PwCustomerCardId == card.PwCustomerCardId;

                    var modulePaymentMethodUserCard = await this._aplicationRepository.GetToListAsync(ez);

                    if (modulePaymentMethodUserCard.Any())
                    {
                        foreach (var item in modulePaymentMethodUserCard)
                        {
                            item.Enabled = false;
                            await this._aplicationRepository.UpdateAsync(item);
                        }
                    }
                }
            }

            if (findCard)
            {
                await this._aplicationRepository.UpdateAsync(objCustomerCards);

                var numCarTDC = objCustomerCards.Where(x => x.CardType == "Credito").ToList().Count();

                if (numCarTDC <= this._environmentVariables.NumRestrictionTotalTDC)
                    UpdatePWPersonRulesPendingPaymentAsync(model.cognitoUserId);

            }

            return findCard ? SetRemoveCardClientResponse(200, "Tarjeta desactivada correctamente", true) :
                              SetRemoveCardClientResponse(404, "No se encontro la tarjeta", false);
        }

        #region METODOS_PRIVADOS

        private RemoveCardClientResponseDto SetRemoveCardClientResponse(int httpCode, string moreInformation, bool statusRequest)
        {
            var response = new RemoveCardClientResponseDto()
            {
                httpCode = httpCode,
                moreInformation = moreInformation,
                statusRequest = statusRequest
            };

            return response;
        }


        private async Task<List<PWDeferredTransaction>> GetDeferredTransactionPending(string cognitoUserId)
        {
            Expression<Func<PWDeferredTransaction, bool>> query = x =>
                                                                 !x.DirectCancel &&
                                                                 x.CognitoUserId == cognitoUserId &&
                                                                (
                                                                // REGLA 1: Sin Parent (Transacción Original)
                                                                (string.IsNullOrEmpty(x.MaasAppIdParent) &&
                                                                 (x.Status.Contains("ERROR_CANCELED") ||
                                                                  x.Status.Contains("ERROR_CONFIRMED") ||
                                                                  x.Status == "PENDING_CONFIRMATION" ||
                                                                  x.Status == "INPROCCESS")) ||
                                                                // REGLA 2: Con Parent (Reintentos / Flujo de Pago de Deuda)                   
                                                                (!string.IsNullOrEmpty(x.MaasAppIdParent) &&
                                                                (x.Status.Contains("ERROR") ||
                                                                new[] { "START_CREATE", "CREATED", "START_CONFIRM", "START_CANCEL", "INPROCCESS", "CREATE_ORDER", "REFUSED" }
                                                               .Contains(x.Status)))
        );

            var lstDeferredTransactionPending = await _aplicationRepository.GetToListAsync(query);

            if (lstDeferredTransactionPending != null && lstDeferredTransactionPending.Count > 1)
                return lstDeferredTransactionPending.OrderBy(x => x.CreateDate).ToList();

            return lstDeferredTransactionPending;
        }


        private void UpdatePWPersonRulesPendingPaymentAsync(string cognitoUserId)
        {
            this._backGroundWorkerBusiness.TaskBackGroundWorker(async scopedProvider =>
            {
                var pwPerson = scopedProvider.GetRequiredService<IUpdatePWPersonRulesPendingPaymentBusiness>();
                await pwPerson.UpdatePWPersonRulesPendingPaymentAsync(cognitoUserId, true);
            });
        }

        #endregion

    }
}