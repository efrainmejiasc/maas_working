using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Linq.Expressions;
using System.Net.NetworkInformation;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWExecuteDeferredOrderBusiness : IPWExecuteDeferredOrderBusiness
    {
        private readonly IMapper _mapper;
        private readonly IPWPersonRepository _pWPersonRepository;
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWHttpRequestService _pwHttpRequestservice;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly BackGroundWorkerBusiness _backGroundWorkerBusiness;
        private readonly IPWCancelDeferredOrderBusiness _pwCancelDeferredOrderBusiness;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;
        private readonly IPWRetrievePersonByDocumentBusiness _pWRetrievePersonByDocumentBusiness;


        public PWExecuteDeferredOrderBusiness(IMapper mapper,
                                              IPWHttpRequestService pwHttpRequestservice,
                                              PWEndPointUrlSettings endPointUrlSettings,
                                              IAplicationRepository aplicationRepository,
                                              IPWPersonRepository pWPersonRepository,
                                              BackGroundWorkerBusiness backGroundWorkerBusiness,
                                              IAppCryptographySecurityBussiness appCryptographySecurityBussiness,
                                              IPWRetrievePersonByDocumentBusiness _pWRetrievePersonByDocumentBusiness,
                                              IPWCancelDeferredOrderBusiness pwCancelDeferredOrderBusiness)
        {
            this._mapper = mapper;
            this._pwHttpRequestservice = pwHttpRequestservice;
            this._endPointUrlSettings = endPointUrlSettings;
            this._aplicationRepository = aplicationRepository;
            this._pWPersonRepository = pWPersonRepository;
            this._backGroundWorkerBusiness = backGroundWorkerBusiness;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
            this._pWRetrievePersonByDocumentBusiness = _pWRetrievePersonByDocumentBusiness;
            this._pwCancelDeferredOrderBusiness = pwCancelDeferredOrderBusiness;
        }

        public async Task<PWExecuteOrderDeferredResponseDto> ExecuteDeferredOrderBusinessAsync(ExecuteOrderTcClientRequestDto model)
        {
            var identificationNumber = (await this._pWPersonRepository.RetrievePersonByCognitoUserId(model.cognitoUserId)).IdentificationNumber;
            if (string.IsNullOrEmpty(identificationNumber))
                return new PWExecuteOrderDeferredResponseDto()
                {
                    httpCode = 404,
                    moreInformation = "No se encontro el numero de identificacion en PWPerson"
                };

            model.successResponse = true;
            var personFromPw = await this._pWRetrievePersonByDocumentBusiness.RetrievePersonByDocumentNumberBusinessAsync(new RetrievePersonByDocumentNumberRequestDto
            {
                cognitoUserId = model.cognitoUserId,
                nroDocumento = identificationNumber
            }
                                                                                                                             );
            if (personFromPw.httpCode >= 400)
                return new PWExecuteOrderDeferredResponseDto()
                {
                    httpCode = personFromPw.httpCode,
                    moreInformation = personFromPw.moreInformation
                };
            else if (personFromPw.data == null)
                return new PWExecuteOrderDeferredResponseDto()
                {
                    httpCode = personFromPw.httpCode,
                    moreInformation = "Payments Way retorno un modelo vacio al consultar persona, ejecutando una orden"
                };


            Expression<Func<PWCustomerCard, bool>> ex = e => e.CognitoUserId == model.cognitoUserId && e.Enabled;
            var objCustomerCard = await _aplicationRepository.GetToListAsync(ex);

            if (objCustomerCard.Count == 0)
                return new PWExecuteOrderDeferredResponseDto()
                {
                    httpCode = 404,
                    moreInformation = "No existen tarjetas agregadas en PWCustomerCard"
                };

            if (personFromPw?.data?.tarjetasguardadas == null)
            {
                return new PWExecuteOrderDeferredResponseDto()
                {
                    httpCode = 404,
                    moreInformation = "Payments Way respondio null en tarjetas guardadas por cliente"
                };
            }

            objCustomerCard.ForEach(card => card.CardLastFourNumber = this._appCryptographySecurityBussiness.Decrypted(card.CardLastFourNumber));
            var last4 = objCustomerCard.FirstOrDefault(x => x.PwCustomerCardId == model.pwCustomerCardId)?.CardLastFourNumber;

            model.card_uuid = personFromPw.data.tarjetasguardadas.Where(x => x.last4 == last4)
                                                                 .OrderByDescending(x => x.creationDate)
                                                                 .FirstOrDefault()?.uuidPl ?? string.Empty;

            if (string.IsNullOrEmpty(model.card_uuid))
            {
                var numeros = string.Empty;
                foreach (var z in personFromPw.data.tarjetasguardadas) { numeros = $"{numeros} {z.last4} "; }

                return new PWExecuteOrderDeferredResponseDto()
                {
                    httpCode = 404,
                    moreInformation = "No existe coincidencia desde Api PW: " + numeros
                };
            }

            await UpdatePwDeferredTransaction(model.cognitoUserId, model.idtransaction.ToString(), "", PaymentWorkflowStatus.EXECUTE_ORDER.ToString());

            var modelRequest = this._mapper.Map<PWExecuteOrderTcClientRequestDto>(model);

            var objExecuteDeferredOrderGlobal = await this._pwHttpRequestservice.PostHttpRequestApiTc<PWExecuteOrderTcClientRequestDto,
                                                                                                PWExecuteOrderDeferredGlobalResponseDto>
                                                                                               (this._endPointUrlSettings.ExecuteDeferredOrder,
                                                                                                modelRequest);
            var objExecuteDeferredOrder = new PWExecuteOrderDeferredResponseDto();
            objExecuteDeferredOrder.httpCode = objExecuteDeferredOrderGlobal.httpCode;
            objExecuteDeferredOrder.statusRequest = objExecuteDeferredOrderGlobal.statusRequest;


            if (objExecuteDeferredOrderGlobal.httpCode >= 200 && objExecuteDeferredOrderGlobal.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objExecuteDeferredOrderGlobal.objJson))
                {
                    objExecuteDeferredOrderGlobal.data = new PWExecuteOrderDeferredGlobalResponse();
                    objExecuteDeferredOrderGlobal.data = JsonConvert.DeserializeObject<PWExecuteOrderDeferredGlobalResponse>(objExecuteDeferredOrderGlobal.objJson);

                    if (!string.IsNullOrEmpty(objExecuteDeferredOrderGlobal.data.item.jsonresponse))
                    {
                        var estados = new List<string> { "CREATED", "SUCCESS", "PENDING_PROCESSOR_RESPONSE", "PENDING_CONFIRMATION" };
                        objExecuteDeferredOrder.data = new PWExecuteOrderDeferredResponse();
                        objExecuteDeferredOrder.data = JsonConvert.DeserializeObject<PWExecuteOrderDeferredResponse>(objExecuteDeferredOrderGlobal.data.item.jsonresponse);


                        if (objExecuteDeferredOrder.data.code >= 200 && objExecuteDeferredOrder.data.code <= 299 && estados.Contains(objExecuteDeferredOrder.data.order.status))
                        {
                            var executeOrderTcClient = SetPwExecuteOrderTcClientDB(objExecuteDeferredOrder, model);
                            await this._aplicationRepository.InsertAsync(executeOrderTcClient);
                        }
                        else
                        {

                            var codeValue = objExecuteDeferredOrder?.data?.code;
                            var statusValue = objExecuteDeferredOrder?.data?.order?.status;
                            var errorCode = objExecuteDeferredOrder.data.order?.transactions?[0]?.error_details?.error_code ?? string.Empty;
                            var errorDescription = objExecuteDeferredOrder.data.order?.transactions?[0]?.error_details?.error_description ?? string.Empty;
                            var validationHash = objExecuteDeferredOrder.data.validation_hash ?? string.Empty;

                            await UpdatePwDeferredTransaction(model.cognitoUserId, model.idtransaction.ToString(), codeValue?.ToString(), statusValue);
                            var executeOrderTcClient = SetPwExecuteOrderTcClientDB(model,
                                                                                   objExecuteDeferredOrderGlobal.objJson,
                                                                                   codeValue,
                                                                                   statusValue,
                                                                                   errorCode,
                                                                                   errorDescription,
                                                                                   validationHash);

                            await this._aplicationRepository.InsertAsync(executeOrderTcClient);

                            return new PWExecuteOrderDeferredResponseDto()
                            {
                                httpCode = 400,
                                moreInformation = objExecuteDeferredOrderGlobal.objJson
                            };
                        }
                    }
                    else
                        Console.WriteLine("JSONRESPONSE es vacio o nulo");
                }
                else
                    objExecuteDeferredOrder.moreInformation = "Payments Way respondio OK, pero sin datos";
            }

            return this._mapper.Map<PWExecuteOrderDeferredResponseDto>(objExecuteDeferredOrder);
        }


        private PWExecuteOrderTcClient SetPwExecuteOrderTcClientDB(PWExecuteOrderDeferredResponseDto re, ExecuteOrderTcClientRequestDto rq)
        {
            var executeOrderTcClient = new PWExecuteOrderTcClient()
            {
                OrderUuid = rq.order_uuid,
                PwResponseTransactionId = rq.idtransaction.ToString(),
                CreateDate = Utilities.TimeColombia(),
                Ip = rq.customer_ip,
                PwResponseStatus = re.data.order.status,
                PwResponseValidationHash = re.data.validation_hash,
                CognitoUserId = rq.cognitoUserId,
                PwResponseCode = re.data.code.ToString(),
                PwResponseErrorCode = re.data.order.transactions[0].error_details != null ? re.data.order.transactions[0].error_details.error_code : string.Empty,
                PwResponseErrorDescription = re.data.order.transactions[0].error_details != null ? re.data.order.transactions[0].error_details.error_description : string.Empty,
                PwCustomerCardId = rq.pwCustomerCardId
            };

            return executeOrderTcClient;
        }

        private PWExecuteOrderTcClient SetPwExecuteOrderTcClientDB(ExecuteOrderTcClientRequestDto rq,
                                                                  string details,
                                                                  int? code,
                                                                  string? status,
                                                                  string? errorCode,
                                                                  string? errorDescription,
                                                                  string? validationHash)
        {
            var result = GetCodeAndDetailsSafelyNewtonsoft(details);
            var executeOrderTcClient = new PWExecuteOrderTcClient()
            {
                OrderUuid = rq.order_uuid,
                PwResponseTransactionId = rq.idtransaction.ToString(),
                CreateDate = Utilities.TimeColombia(),
                Ip = rq.customer_ip,
                PwResponseStatus = !string.IsNullOrEmpty(status) ? status : PaymentWorkflowStatus.ERROR_EXECUTE_ORDER.ToString(),
                PwResponseValidationHash = !string.IsNullOrEmpty(validationHash) ? validationHash : "FAILED",
                CognitoUserId = rq.cognitoUserId,
                PwResponseCode = (code != null && code > 0) ? code.ToString() : "400",
                PwResponseErrorCode = !string.IsNullOrEmpty(errorCode) ? errorCode : code.ToString(),
                PwResponseErrorDescription = !string.IsNullOrEmpty(errorDescription) ? errorDescription : "FAILED",
                PwCustomerCardId = rq.pwCustomerCardId
            };

            return executeOrderTcClient;
        }



        private async Task<PWDeferredTransaction> UpdatePwDeferredTransaction(string cognitoUserId,
                                                                              string transactionId,
                                                                              string? httpcode,
                                                                              string? status)
        {
            if (string.IsNullOrEmpty(transactionId))
                return null;

            Expression<Func<PWDeferredTransaction, bool>> ez = e => e.CognitoUserId == cognitoUserId &&
                                                                    (e.PwResponseTransactionId == transactionId ||
                                                                     e.ParentPwTransactionId == transactionId);
            var pwDeferredTransaction = await this._aplicationRepository.GetFirstOrDefaultAsync(ez);

            if (pwDeferredTransaction != null)
            {
                httpcode = !string.IsNullOrEmpty(httpcode) ? httpcode : string.Empty;
                pwDeferredTransaction.PwResponseTransactionId = transactionId;
                pwDeferredTransaction.Status = string.IsNullOrEmpty(status) ? PaymentWorkflowStatus.ERROR_EXECUTE_ORDER.ToString() : status;
                pwDeferredTransaction = await this._aplicationRepository.UpdateEntityNotTrackingAsync(pwDeferredTransaction);
            }

            return pwDeferredTransaction;
        }


        public static (int code, string details) GetCodeAndDetailsSafelyNewtonsoft(string jsonString)
        {
            if (string.IsNullOrWhiteSpace(jsonString))
            {
                return (0, string.Empty);
            }

            // Validar y parsear JSON principal
            var mainObject = JObject.Parse(jsonString);
            if (mainObject == null)
            {
                return (0, string.Empty);
            }

            // Validar que existe "item"
            var itemToken = mainObject["item"];
            if (itemToken == null || itemToken.Type == JTokenType.Null)
            {
                return (0, string.Empty);
            }

            // Validar que existe "jsonresponse" dentro de "item"
            var jsonResponseToken = itemToken["jsonresponse"];
            if (jsonResponseToken == null || jsonResponseToken.Type == JTokenType.Null)
            {
                return (0, string.Empty);
            }

            var jsonResponseString = jsonResponseToken.ToString();
            if (string.IsNullOrWhiteSpace(jsonResponseString))
            {
                return (0, string.Empty);
            }

            // Validar y parsear el JSON interno
            var innerObject = JObject.Parse(jsonResponseString);
            if (innerObject == null)
            {
                return (0, string.Empty);
            }

            // Obtener code con validación
            var codeToken = innerObject["code"];
            var code = (codeToken != null && codeToken.Type != JTokenType.Null) ? codeToken.ToObject<int>() : 0;

            // Obtener details con validación
            var detailsToken = innerObject["details"];
            var details = (detailsToken != null && detailsToken.Type != JTokenType.Null) ? detailsToken.ToString() : string.Empty;

            return (code, details);
        }

        private void CancelTransaction(string cognitoUserId, string idTransaction, string order)
        {
            var cancelTransactionRequest = new CancelDeferredOrderRequestDto()
            {
                cognitoUserId = cognitoUserId,
                reference = idTransaction,
                order_uuid = order,
                directCancel = true
            };

            this._backGroundWorkerBusiness.TaskBackGroundWorker(async scopedProvider =>
            {
                var pwCancelTransaction = scopedProvider.GetRequiredService<IPWCancelDeferredOrderBusiness>();
                await pwCancelTransaction.CancelDeferredOrderBusinessAsync(cancelTransactionRequest);
            });

        }
    }
}
