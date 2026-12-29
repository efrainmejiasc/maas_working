using Amazon.Util;
using AutoMapper;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using EnvironmentVariables = Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass.EnvironmentVariables;
using Microsoft.Extensions.DependencyInjection;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWRetrieveCardClientBusiness : IPWRetrieveCardClientBusiness
    {
        private readonly IMapper _mapper;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;
        private readonly IPWRetrievePersonByDocumentBusiness _pWRetrievePersonByDocumentBusiness;
        private readonly EnvironmentVariables _environmentVariables;

        public PWRetrieveCardClientBusiness(IMapper mapper,
                                            IAplicationRepository aplicationRepository,
                                            IAppCryptographySecurityBussiness appCryptographySecurityBussiness,
                                            IPWRetrievePersonByDocumentBusiness pWRetrievePersonByDocumentBusiness,
                                            EnvironmentVariables _environmentVariables)
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
            this._pWRetrievePersonByDocumentBusiness = pWRetrievePersonByDocumentBusiness;
            this._environmentVariables = _environmentVariables;
        }
        public async Task<RetrieveCardClientModuleResponseDto> RetrieveCardClientAsync(string cognitoUserId, string cardType = "")
        {
            string[] valoresPermitidos = { "", "null", "d", "c" };

            if (cardType != null && !valoresPermitidos.Contains(cardType.ToLower()))
                return SetRetrieveClientCardResponse(400, "Valor cardType no es valido", false);

            Expression<Func<PWPerson, bool>> et = e => e.CognitoUserId == cognitoUserId && e.Enabled;
            var objPerson = await _aplicationRepository.GetFirstOrDefaultAsync(et);

            if (objPerson == null)
                return SetRetrieveClientCardResponse(404, "No encontramos personas asociadas a ese CognitoUserId en PwPerson", false);

            var personFromPwRequest = new RetrievePersonByDocumentNumberRequestDto { cognitoUserId = cognitoUserId, nroDocumento = objPerson.IdentificationNumber };
            var personFromPw = await this._pWRetrievePersonByDocumentBusiness.RetrievePersonByDocumentNumberBusinessAsync(personFromPwRequest);
            if (personFromPw.httpCode == 404)
                return SetRetrieveClientCardResponse(404, "El usuario no fue encontrado en la API de PaymentsWay", false);

            //Se envia el parametro "null" para obtener todas y hacer conteo en el backend
            var objCustomerCard = await _aplicationRepository.GetListModuleCardClientAsync(cognitoUserId, "null");
            if (objCustomerCard.Count == 0)
                return SetRetrieveCardClientModuleResponse();



            var paymentPending = await GetDeferredTransactionPending(cognitoUserId);
            var paymentPendingCount = paymentPending.Count();

            var objCustomerCardTDC = objCustomerCard.Where(x => x.CardType.ToLower() == "credito")
                                                    .GroupBy(x => x.PwCustomerCardId)
                                                    .Select(g => g.First())
                                                    .ToList();

            var objCustomerCardTDD = objCustomerCard.Where(x => x.CardType.ToLower() == "debito")
                                                    .GroupBy(x => x.PwCustomerCardId)
                                                    .Select(g => g.First())
                                                    .ToList();

            var countCardTDC = objCustomerCardTDC.Count();
            var countCardTDD = objCustomerCardTDD.Count();
            var totalCard = objCustomerCard.GroupBy(x => x.PwCustomerCardId).Count();

            foreach (var card in objCustomerCard)
            {
                card.CardExpiration = this._appCryptographySecurityBussiness.Decrypted(card.CardExpiration);
                card.CardLastFourNumber = this._appCryptographySecurityBussiness.Decrypted(card.CardLastFourNumber);
                if (paymentPendingCount > 0)
                    card.PendingPayment = paymentPending.Count > 0 ? paymentPending.FirstOrDefault(x => x.PwCustomerCardId == card.PwCustomerCardId) != null : false;
            }

            var ruleAddCasePaymentPending = paymentPendingCount > 0 &&
                                            countCardTDC >= this._environmentVariables.NumRestrictionTotalTDC &&
                                            objPerson.RuleAddCardCasePendingPending ? true : false;

            var objCards = SetRetrieveClientCardResponse(200,
                                                         "Exito recuperando tarjetas activas",
                                                         true,
                                                         cardType == "c" ? objCustomerCardTDC :
                                                         (cardType == "d" ? objCustomerCardTDD : objCustomerCard));


            return MapToModuleResponse(objCards, totalCard, countCardTDC, countCardTDD, ruleAddCasePaymentPending);
        }


        #region METODOS_PRIVADOS  

        private RetrieveCardClientModuleResponseDto SetRetrieveClientCardResponse(int httpCode, string moreInformation, bool statusRequest)
        {
            var response = new RetrieveCardClientModuleResponseDto()
            {
                httpCode = httpCode,
                moreInformation = moreInformation,
                statusRequest = statusRequest
            };

            return response;
        }

        private RetrieveCardClientResponseDto SetRetrieveClientCardResponse(int httpCode, string moreInformation, bool statusRequest, List<PWCustomerCardResponse> data)
        {
            var response = new RetrieveCardClientResponseDto()
            {
                httpCode = httpCode,
                moreInformation = moreInformation,
                statusRequest = statusRequest,
                data = data
            };

            return response;
        }

        private RetrieveCardClientModuleResponseDto MapToModuleResponse(RetrieveCardClientResponseDto input,
                                                                        int totalCard,
                                                                        int totalCardTDC,
                                                                        int totalCardTDD,
                                                                        bool ruleAddCasePaymentPending)
        {
            if (input?.data == null || !input.data.Any())
                return SetRetrieveCardClientModuleResponse(input, null, totalCard, totalCardTDC, totalCardTDD, ruleAddCasePaymentPending);

            var lstCustomerCardResponse = new List<CustomerCardResponse>();

            var groupedCards = input.data.GroupBy(x => x.PwCustomerCardId);

            foreach (var group in groupedCards)
            {
                var pwCustomerCardId = group.Key;
                var firstCardItem = group.First();

                var singleCustomercardResponse = new CustomerCardResponse
                {
                    pwCustomerCardId = pwCustomerCardId,
                    createDate = firstCardItem.CreateDate,
                    pwResponseBrand = firstCardItem.PwResponseBrand,
                    pwResponseBank = firstCardItem.PwResponseBank,
                    cardLastFourNumber = firstCardItem.CardLastFourNumber,
                    cardExpiration = firstCardItem.CardExpiration,
                    cardType = firstCardItem.CardType,
                    defaultCard = firstCardItem.DefaultCard,
                    pendingPayment = firstCardItem.PendingPayment,
                    modules = group
                        .Where(x => x.ModulePaymentMethodUserCardId != 0 &&
                                   x.ModuleName != null)
                        .Select(x => new CustomerCardModuleResponse
                        {
                            modulePaymentMethodCardId = x.ModulePaymentMethodCardId,
                            moduleName = x.ModuleName,
                            modulePaymentMethodUserCardId = x.ModulePaymentMethodUserCardId
                        }).ToList()
                };

                lstCustomerCardResponse.Add(singleCustomercardResponse);
            }

            // Ordenar por ID (opcional)
            lstCustomerCardResponse = lstCustomerCardResponse.OrderByDescending(x => x.createDate).ToList();

            return SetRetrieveCardClientModuleResponse(input,
                                                       lstCustomerCardResponse,
                                                       totalCard,
                                                       totalCardTDC,
                                                       totalCardTDD,
                                                       ruleAddCasePaymentPending);
        }

        private RetrieveCardClientModuleResponseDto SetRetrieveCardClientModuleResponse(RetrieveCardClientResponseDto input,
                                                                                        List<CustomerCardResponse> lstCustomerCardResponse,
                                                                                        int totalCard,
                                                                                        int totalCardTDC,
                                                                                        int totalCardTDD,
                                                                                        bool ruleAddCasePaymentPending)
        {
            return new RetrieveCardClientModuleResponseDto
            {
                statusRequest = input.statusRequest,
                httpCode = input.httpCode,
                httpMessage = input.httpMessage,
                moreInformation = input.moreInformation,
                objJson = input.objJson,
                data = lstCustomerCardResponse,
                businessData = new CustomerCardBusinessResponse
                {
                    numRestrictionTotalCard = this._environmentVariables.NumRestrictionTotalCard,
                    numRestrictionTotalTDC = this._environmentVariables.NumRestrictionTotalTDC,
                    numRestrictionTotalTDD = this._environmentVariables.NumRestrictionTotalTDD,
                    totalCard = totalCard,
                    totalCardTDC = totalCardTDC,
                    totalCardTDD = totalCardTDD,
                    ruleAddCasePaymentPending = ruleAddCasePaymentPending
                }
            };
        }


        private RetrieveCardClientModuleResponseDto SetRetrieveCardClientModuleResponse()
        {
            return new RetrieveCardClientModuleResponseDto
            {
                statusRequest = false,
                httpCode = 404,
                httpMessage = "No posee tarjetas asociadas",
                moreInformation = null,
                objJson = null,
                data = null,
                businessData = new CustomerCardBusinessResponse
                {
                    numRestrictionTotalCard = this._environmentVariables.NumRestrictionTotalCard,
                    numRestrictionTotalTDC = this._environmentVariables.NumRestrictionTotalTDC,
                    numRestrictionTotalTDD = this._environmentVariables.NumRestrictionTotalTDD,
                    totalCard = 0,
                    totalCardTDC = 0,
                    totalCardTDD = 0,
                    ruleAddCasePaymentPending = false
                }
            };
        }

        private async Task<List<PWDeferredTransaction>> GetDeferredTransactionPending(string cognitoUserId)
        {
            Expression<Func<PWDeferredTransaction, bool>> query = x =>
                                                        x.CognitoUserId == cognitoUserId &&
                                                       !x.DirectCancel && (
                         // CASO 1: Si NO tiene Parent, forzamos que sea ERROR
                         (string.IsNullOrEmpty(x.MaasAppIdParent) && x.Status.Contains("ERROR_CONFIRMED")) ||
                         // CASO 2: Si SÍ tiene Parent, permitimos los estados específicos
                         (!string.IsNullOrEmpty(x.MaasAppIdParent) &&
                                    (x.Status.Contains("REFUSED") ||
                                     x.Status.Contains("ERROR_CANCELED") ||
                                     x.Status.Contains("ERROR_CONFIRMED") ||
                                     x.Status.Contains("ERROR_CREATE_TRANSACTION") ||
                                     x.Status.Contains("ERROR_CREATE_ORDER") ||
                                     x.Status.Contains("ERROR_EXECUTE_ORDER")))
                         );

            var lst = await _aplicationRepository.GetToListAsync(query);

            return (lst ?? new List<PWDeferredTransaction>())
                .OrderBy(x => x.CreateDate)
                .ToList();
        }

        #endregion
    }

}

