using AutoMapper;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Linq.Expressions;
using System.Text;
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
    public class PWExecuteOrderTcClientBusiness : IPWExecuteOrderTcClientBusiness
    {
        private readonly IMapper _mapper;
        private readonly IPWPersonRepository _pWPersonRepository;
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWHttpRequestService _pwHttpRequestservice;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;
        private readonly IPWRetrievePersonByDocumentBusiness _pWRetrievePersonByDocumentBusiness;


        public PWExecuteOrderTcClientBusiness(IMapper mapper,
                                              IPWHttpRequestService pwHttpRequestservice,
                                              PWEndPointUrlSettings endPointUrlSettings,
                                              IAplicationRepository aplicationRepository,
                                              IPWPersonRepository pWPersonRepository,
                                              IAppCryptographySecurityBussiness appCryptographySecurityBussiness,
                                              IPWRetrievePersonByDocumentBusiness pWRetrievePersonByDocumentBusiness)
        {
            this._mapper = mapper;
            this._pwHttpRequestservice = pwHttpRequestservice;
            this._endPointUrlSettings = endPointUrlSettings;
            this._aplicationRepository = aplicationRepository;
            this._pWPersonRepository = pWPersonRepository;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
            this._pWRetrievePersonByDocumentBusiness = pWRetrievePersonByDocumentBusiness;
        }

        public async Task<ExecuteOrderTcClientResponseDto> ExecuteOrderTcClientBusinessAsync(ExecuteOrderTcClientRequestDto model)
        {
            var identificationNumber = (await this._pWPersonRepository.RetrievePersonByCognitoUserId(model.cognitoUserId)).IdentificationNumber;
            if (string.IsNullOrEmpty(identificationNumber))
                return new ExecuteOrderTcClientResponseDto()
                {
                    httpCode = 404,
                    moreInformation = "No se encontro el numero de identificacion en PWPerson"
                };

            model.successResponse = true;
            var personFromPw = await this._pWRetrievePersonByDocumentBusiness.RetrievePersonByDocumentNumberBusinessAsync(new RetrievePersonByDocumentNumberRequestDto
            {
                cognitoUserId = model.cognitoUserId,
                nroDocumento = identificationNumber
            });
            if (personFromPw.httpCode >= 400)
                return new ExecuteOrderTcClientResponseDto()
                {
                    httpCode = personFromPw.httpCode,
                    moreInformation = personFromPw.moreInformation
                };
            else if (personFromPw.data == null)
                return new ExecuteOrderTcClientResponseDto()
                {
                    httpCode = personFromPw.httpCode,
                    moreInformation = "Payments Way retorno un modelo vacio al consultar persona, ejecutando una orden"
                };


            Expression<Func<PWCustomerCard, bool>> ex = e => e.CognitoUserId == model.cognitoUserId && e.Enabled;
            var objCustomerCard = await _aplicationRepository.GetToListAsync(ex);

            if (objCustomerCard.Count == 0)
                return new ExecuteOrderTcClientResponseDto()
                {
                    httpCode = 404,
                    moreInformation = "No existen tarjetas agregadas en PWCustomerCard"
                };

            if (personFromPw?.data?.tarjetasguardadas == null)
            {
                return new ExecuteOrderTcClientResponseDto()
                {
                    httpCode = 404,
                    moreInformation = "Payments Way respondio null en tarjetas guardadas por cliente"
                };
            }

            objCustomerCard.ForEach(card => card.CardLastFourNumber = this._appCryptographySecurityBussiness.Decrypted(card.CardLastFourNumber));
            var last4 = objCustomerCard.Where(x => x.PwCustomerCardId == model.pwCustomerCardId).FirstOrDefault().CardLastFourNumber;

            model.card_uuid = personFromPw.data.tarjetasguardadas.Where(x => x.last4 == last4)
                                                                 .OrderByDescending(x => x.creationDate)
                                                                 .FirstOrDefault()?.uuidPl ?? string.Empty;

            if (string.IsNullOrEmpty(model.card_uuid))
            {
                var sb = new StringBuilder();
                foreach (var z in personFromPw.data.tarjetasguardadas)
                    sb.Append(z.last4).Append(" ");

                return new ExecuteOrderTcClientResponseDto()
                {
                    httpCode = 404,
                    moreInformation = "No existe coincidencia desde Api PW: " + sb.ToString().Trim()
                };
            }

            var modelRequest = this._mapper.Map<PWExecuteOrderTcClientRequestDto>(model);

            var objExecuteOrderTcClientGlobal = await this._pwHttpRequestservice.PostHttpRequestApiTc<PWExecuteOrderTcClientRequestDto,
                                                                                                PWExecuteOrderTcClientGlobalResponseDto>
                                                                                                (this._endPointUrlSettings.ExecuteOrderTcClient,
                                                                                                 modelRequest,
                                                                                                 model.cognitoUserId);


            var objExecuteOrderTcClient = new PWExecuteOrderTcClientResponseDto();
            objExecuteOrderTcClient.httpCode = objExecuteOrderTcClientGlobal.httpCode;
            objExecuteOrderTcClient.statusRequest = objExecuteOrderTcClientGlobal.statusRequest;

            if (objExecuteOrderTcClientGlobal.httpCode >= 200 && objExecuteOrderTcClientGlobal.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objExecuteOrderTcClientGlobal.objJson))
                {
                    objExecuteOrderTcClientGlobal.data = new PWExecuteOrderTcClientGlobalResponse();
                    objExecuteOrderTcClientGlobal.data = JsonConvert.DeserializeObject<PWExecuteOrderTcClientGlobalResponse>(objExecuteOrderTcClientGlobal.objJson);

                    if (!string.IsNullOrEmpty(objExecuteOrderTcClientGlobal.data.jsonresponse))
                    {
                        objExecuteOrderTcClient.data = new ExecuteOrderTcClientResponse();
                        objExecuteOrderTcClient.data = JsonConvert.DeserializeObject<ExecuteOrderTcClientResponse>(objExecuteOrderTcClientGlobal.data.jsonresponse);
                        if (objExecuteOrderTcClient.data.code >= 200 && objExecuteOrderTcClient.data.code <= 299)
                        {
                            var executeOrderTcClient = SetPwExecuteOrderTcClientDB(objExecuteOrderTcClient, model);
                            await this._aplicationRepository.InsertAsync(executeOrderTcClient);
                        }
                        else
                        {
                            var executeOrderTcClient = SetPwExecuteOrderTcClientDB(model,
                                                                                   objExecuteOrderTcClient.data.details,
                                                                                   objExecuteOrderTcClient.data.code);

                            await this._aplicationRepository.InsertAsync(executeOrderTcClient);
                            return new ExecuteOrderTcClientResponseDto()
                            {
                                httpCode = 400,
                                moreInformation = objExecuteOrderTcClient.data.details
                            };
                        }
                    }
                    else
                        Console.WriteLine("JSONRESPONSE es vacio o nulo");
                }
                else
                    objExecuteOrderTcClient.moreInformation = "Payments Way respondio OK, pero sin datos";
            }

            return this._mapper.Map<ExecuteOrderTcClientResponseDto>(objExecuteOrderTcClient);
        }


        #region METODOS_PRIVADOS

        private PWExecuteOrderTcClient SetPwExecuteOrderTcClientDB(PWExecuteOrderTcClientResponseDto re, ExecuteOrderTcClientRequestDto rq)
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
                                                                  int code)
        {
            var executeOrderTcClient = new PWExecuteOrderTcClient()
            {
                OrderUuid = rq.order_uuid,
                PwResponseTransactionId = rq.idtransaction.ToString(),
                CreateDate = Utilities.TimeColombia(),
                Ip = rq.customer_ip,
                PwResponseStatus = details,
                PwResponseValidationHash = "NO APLICA: " + details,
                CognitoUserId = rq.cognitoUserId,
                PwResponseCode = code.ToString(),
                PwResponseErrorCode = code.ToString(),
                PwResponseErrorDescription = details,
                PwCustomerCardId = rq.pwCustomerCardId
            };

            return executeOrderTcClient;
        }

        #endregion

    }
}





