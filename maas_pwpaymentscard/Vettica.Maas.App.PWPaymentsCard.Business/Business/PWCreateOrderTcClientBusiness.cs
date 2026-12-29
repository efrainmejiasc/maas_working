using Newtonsoft.Json;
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
    public class PWCreateOrderTcClientBusiness : IPWCreateOrderTcClientBusiness
    {
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWHttpRequestService _pwHttpRequestservice;
        private readonly PWAuthSettings _pwAuthSettings;
        private readonly IAplicationRepository _aplicationRepository;

        public PWCreateOrderTcClientBusiness(IPWHttpRequestService pwHttpRequestservice,
                                              PWEndPointUrlSettings endPointUrlSettings,
                                              PWAuthSettings pwAuthSettings,
                                              IAplicationRepository aplicationRepository)
        {
            this._pwHttpRequestservice = pwHttpRequestservice;
            this._endPointUrlSettings = endPointUrlSettings;
            this._pwAuthSettings = pwAuthSettings;
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<PWCreateOrderTcClientResponseDto> CreateOrderTcClientBusinessAsync(CreateOrderTcClientRequestDto model)
        {
            var modelRequest = MapToPWCreateOrderTcClientRequestDto(model);
            modelRequest.form_id = GetFormId(model.moduleName);
            modelRequest.terminal_id = GetTerminalId(model.moduleName);

            var objCreateOrderTcClient = await this._pwHttpRequestservice.PostHttpRequestApiTc<PWCreateOrderTcClientRequestDto,
                                                                                               PWCreateOrderTcClientResponseDto>
                                                                                               (this._endPointUrlSettings.CreateOrderTcClient,
                                                                                               modelRequest,
                                                                                               model.cognitoUserId);

            if (objCreateOrderTcClient.httpCode >= 200 && objCreateOrderTcClient.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objCreateOrderTcClient.objJson))
                {
                    objCreateOrderTcClient.data = JsonConvert.DeserializeObject<CreateOrderTcClientResponse>(objCreateOrderTcClient.objJson);

                    var orderTcClient = SetPwOrderTcClientDB(model, objCreateOrderTcClient);
                    await this._aplicationRepository.InsertAsync(orderTcClient);
                }
                else
                    objCreateOrderTcClient.moreInformation = "Payments Way respondio OK, pero sin datos";
            }

            return objCreateOrderTcClient;
        }



        #region METODOS_PRIVADOS

        private PWOrderTcClient SetPwOrderTcClientDB(CreateOrderTcClientRequestDto x, PWCreateOrderTcClientResponseDto r)
        {
            var orderTcClient = new PWOrderTcClient()
            {
                Reference = x.reference,
                Description = x.description,
                Installments = x.extra_data.payment.installments,
                CreateDate = Utilities.TimeColombia(),
                PwResponseUuid = r.data.order.uuid,
                PwResponseStatus = r.data.order.status,
                PwResponseClient = r.data.order.customer,
                PwResponseAmount = r.data.order.amount / 100,
                PwResponsePaid = r.data.order.paid,
                PwResponseClientUuid = r.data.client.uuid,
                PwResponseValidationHash = r.data.validation_hash,
                CognitoUserId = x.cognitoUserId,
                Deferred = false
            };

            return orderTcClient;
        }

        private PWCreateOrderTcClientRequestDto MapToPWCreateOrderTcClientRequestDto(CreateOrderTcClientRequestDto source)
        {
            var destination = new PWCreateOrderTcClientRequestDto
            {
                url_ok = source.url_ok,
                url_ko = source.url_ko,
                description = source.description,
                reference = source.reference,
                dynamic_descriptor = source.dynamic_descriptor,
                form_id = source.form_id,
                terminal_id = source.terminal_id,
                extra_data = new ExtraDataCreateOrderTcClientRequest
                {
                    payment = new PaymentCreateOrderTcClientRequest
                    {
                        installments = source.extra_data.payment.installments
                    }
                }
            };

            return destination;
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
