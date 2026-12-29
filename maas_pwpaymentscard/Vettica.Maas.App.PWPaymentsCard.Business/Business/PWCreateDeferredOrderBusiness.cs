using AutoMapper;
using Newtonsoft.Json;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{

    public class PWCreateDeferredOrderBusiness : IPWCreateDeferredOrderBusiness
    {
        private readonly IMapper _mapper;
        private readonly PWAuthSettings _pwAuthSettings;
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWHttpRequestService _pwHttpRequestservice;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IPWRetrievePersonByDocumentBusiness _pWRetrievePersonByDocumentBusiness;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;
        public PWCreateDeferredOrderBusiness(IMapper mapper,
                                             IPWHttpRequestService pwHttpRequestservice,
                                             PWEndPointUrlSettings endPointUrlSettings,
                                             PWAuthSettings pwAuthSettings,
                                             IAplicationRepository aplicationRepository,
                                             IPWRetrievePersonByDocumentBusiness pWRetrievePersonByDocumentBusiness,
                                             IAppCryptographySecurityBussiness appCryptographySecurityBussiness)
        {
            this._mapper = mapper;
            this._pwHttpRequestservice = pwHttpRequestservice;
            this._endPointUrlSettings = endPointUrlSettings;
            this._pwAuthSettings = pwAuthSettings;
            this._aplicationRepository = aplicationRepository;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
            this._pWRetrievePersonByDocumentBusiness = pWRetrievePersonByDocumentBusiness;
        }


        public async Task<PWCreateDeferredOrderResponseDto> CreateDeferredOrderBusinessAsync(CreateDeferredOrderRequestDto model, string maasAppId = "")
        {
            Expression<Func<PWPerson, bool>> ex = e => e.CognitoUserId == model.cognitoUserId && e.Enabled;
            var pwPerson = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            if (pwPerson == null)
                return new PWCreateDeferredOrderResponseDto()
                {
                    httpCode = 422,
                    moreInformation = "El usuario no existe o no esta habilitado en PWPerson"
                };

            var personFromPw = await this._pWRetrievePersonByDocumentBusiness.RetrievePersonByDocumentNumberBusinessAsync(new RetrievePersonByDocumentNumberRequestDto
            {
                cognitoUserId = model.cognitoUserId,
                nroDocumento = pwPerson.IdentificationNumber
            });
            if (personFromPw.httpCode >= 400)
                return new PWCreateDeferredOrderResponseDto()
                {
                    httpCode = personFromPw.httpCode,
                    moreInformation = personFromPw.moreInformation
                };
            else if (personFromPw.data == null)
                return new PWCreateDeferredOrderResponseDto()
                {
                    httpCode = personFromPw.httpCode,
                    moreInformation = "Payments Way retorno un modelo vacio al consultar persona, creando la orden deferred"
                };

            // Validar si el usuario tiene tarjetas guardadas
            Expression<Func<PWCustomerCard, bool>> exn = e => e.CognitoUserId == model.cognitoUserId && e.Enabled;
            var objCustomerCard = await _aplicationRepository.GetToListAsync(exn);

            if (objCustomerCard.Count == 0)
                return new PWCreateDeferredOrderResponseDto()
                {
                    httpCode = 404,
                    moreInformation = "No existen tarjetas agregadas en PWCustomerCard"
                };

            objCustomerCard.ForEach(card => card.CardLastFourNumber = this._appCryptographySecurityBussiness.Decrypted(card.CardLastFourNumber));
            var last4 = objCustomerCard.FirstOrDefault(x => x.PwCustomerCardId == model.pwCustomerCardId)?.CardLastFourNumber;

            if (personFromPw?.data?.tarjetasguardadas == null)
            {
                return new PWCreateDeferredOrderResponseDto()
                {
                    httpCode = 404,
                    moreInformation = "Payments Way respondio null en tarjetas guardadas por cliente"
                };
            }

            var card_uuid = personFromPw.data.tarjetasguardadas.Where(x => x.last4 == last4)
                                                               .OrderByDescending(x => x.creationDate)
                                                               .FirstOrDefault()?.uuidPl ?? string.Empty;
            if (string.IsNullOrEmpty(card_uuid))
            {
                var numeros = string.Empty;
                foreach (var z in personFromPw.data.tarjetasguardadas) { numeros = $"{numeros} {z.last4} "; }

                return new PWCreateDeferredOrderResponseDto()
                {
                    httpCode = 404,
                    moreInformation = "No existe coincidencia desde Api PW: " + numeros
                };
            }

            if (personFromPw?.data?.tarjetasguardadas == null || personFromPw.data.tarjetasguardadas.Count == 0)
                return new PWCreateDeferredOrderResponseDto()
                {
                    httpCode = 422,
                    moreInformation = "No se encontro el customer_ext_id"
                };

            var customerId = personFromPw.data.tarjetasguardadas[0].customerId;

            if (string.IsNullOrWhiteSpace(customerId))
                return new PWCreateDeferredOrderResponseDto()
                {
                    httpCode = 422,
                    moreInformation = "El customer_ext_id es nulo o vacio"
                };

            model.customer_ext_id = customerId;

            var modelRequest = this._mapper.Map<PWCreateDeferredOrderRequestDto>(model);
            modelRequest.terminal_id = GetTerminalId(model.moduleName);
            modelRequest.form_id = GetFormId(model.moduleName).ToString();
            modelRequest.api_key = this._pwAuthSettings.ApiKey;
            modelRequest.customer_ext_id = model.customer_ext_id;
            modelRequest.hasCardToken = true;
            modelRequest.idPerson = Convert.ToInt32(pwPerson.PwResponsePersonId);
            modelRequest.cardToken = card_uuid;

            var objCreateDeferredOrder = await this._pwHttpRequestservice.PostHttpRequestApiTc<PWCreateDeferredOrderRequestDto,
                                                                                               PWCreateDeferredOrderResponseDto>
                                                                                              (this._endPointUrlSettings.CreateDeferredOrder,
                                                                                               modelRequest);

            if (objCreateDeferredOrder.httpCode >= 200 && objCreateDeferredOrder.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objCreateDeferredOrder.objJson))
                {
                    objCreateDeferredOrder.data = JsonConvert.DeserializeObject<CreateDeferredOrderResponse>(objCreateDeferredOrder.objJson);

                    var orderTcClient = SetPwOrderTcClientDB(model, objCreateDeferredOrder);
                    await this._aplicationRepository.InsertAsync(orderTcClient);
                    await UpdatePwDeferredTransaction(model.cognitoUserId, maasAppId, model.reference, PaymentWorkflowStatus.CREATE_ORDER.ToString());
                }
                else
                    objCreateDeferredOrder.moreInformation = "Payments Way respondio OK, pero sin datos";
            }
            else
                await UpdatePwDeferredTransaction(model.cognitoUserId, maasAppId, model.reference, PaymentWorkflowStatus.ERROR_CREATE_ORDER.ToString() + "_" + objCreateDeferredOrder.httpCode.ToString());

            return objCreateDeferredOrder;
        }

        #region METODOS_PRIVADOS

        private PWOrderTcClient SetPwOrderTcClientDB(CreateDeferredOrderRequestDto x, PWCreateDeferredOrderResponseDto r)
        {
            var orderTcClient = new PWOrderTcClient()
            {
                Reference = x.reference,
                Description = x.description,
                Installments = x.extra_data.payment.installments,
                CreateDate = Utilities.TimeColombia(),
                PwResponseUuid = r.data.item.order.uuid,
                PwResponseStatus = r.data.item.order.status,
                PwResponseClient = r.data.item.order.customer,
                PwResponseAmount = r.data.item.order.amount / 100,
                PwResponsePaid = r.data.item.order.paid,
                PwResponseClientUuid = r.data.item.client.uuid,
                PwResponseValidationHash = r.data.item.validation_hash,
                CognitoUserId = x.cognitoUserId,
                Deferred = true,
                PwMessageResponse = r.data.item.message,
                PwCodeResponse = r.data.item.code,
            };

            return orderTcClient;
        }

        private async Task<PWDeferredTransaction> UpdatePwDeferredTransaction(string cognitoUserId,
                                                                                string maasAppId,
                                                                                string transactionId,
                                                                                string status)
        {
            if (string.IsNullOrEmpty(maasAppId))
                return null;

            Expression<Func<PWDeferredTransaction, bool>> ez = e => e.CognitoUserId == cognitoUserId &&
                                                                     (e.MaasAppId == maasAppId ||
                                                                      e.MaasAppIdParent == maasAppId);
            var pwDeferredTransaction = await this._aplicationRepository.GetFirstOrDefaultAsync(ez);

            if (pwDeferredTransaction == null)
                return null;

            var transactionParent = string.Empty;

            if (!string.IsNullOrEmpty(pwDeferredTransaction.MaasAppIdParent))
            {
                Expression<Func<PWDeferredTransaction, bool>> ezz = e => e.CognitoUserId == cognitoUserId &&
                                                                     e.MaasAppIdParent == pwDeferredTransaction.MaasAppIdParent;

                var parent = await this._aplicationRepository.GetFirstOrDefaultAsync(ezz);
                if (parent != null)
                    transactionParent = parent.PwResponseTransactionId;
            }



            pwDeferredTransaction.PwResponseTransactionId = transactionId;
            pwDeferredTransaction.Status = status;
            pwDeferredTransaction.ParentPwTransactionId = !string.IsNullOrEmpty(transactionParent) ? transactionParent : string.Empty;
            pwDeferredTransaction = await this._aplicationRepository.UpdateEntityNotTrackingAsync(pwDeferredTransaction);

            return pwDeferredTransaction;
        }

        public int GetFormId(string moduleName)
        {
            return this._pwAuthSettings.FormIdCabify;
        }


        public int GetTerminalId(string moduleName)
        {
            return this._pwAuthSettings.TerminalIdCabify;
        }


        #endregion
    }
}


