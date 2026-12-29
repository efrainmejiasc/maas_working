using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class SendSmsBusiness : ISendSmsBusiness
    {
        private readonly ILogger<SendSmsBusiness> _logger;
        private readonly IMaasHttpRequestService _maasHttpRequestService;
        private readonly OrchestratorEndPointUrlSettings _orchestratorEndPointUrlSettings;
        public SendSmsBusiness(ILogger<SendSmsBusiness> logger,
                                IMaasHttpRequestService maasHttpRequestService,
                                OrchestratorEndPointUrlSettings orchestratorEndPointUrlSettings)
        {
            this._logger = logger;
            this._maasHttpRequestService = maasHttpRequestService;
            this._orchestratorEndPointUrlSettings = orchestratorEndPointUrlSettings;
        }

        public async Task<SendSmsResponseDto> SendSmsAsync(SendSmsRequestDto model)
        {
            var json_content = JsonConvert.SerializeObject(model);
            var url = this._orchestratorEndPointUrlSettings.UrlBase + this._orchestratorEndPointUrlSettings.SendSms;
            var response = await this._maasHttpRequestService.Post<SendSmsResponseDto>(url, json_content);
            if (response.httpCode != 200)
                this._logger.LogError("Error al enviar SMS: SendSmsBusiness/SendSmsAsync");

            return response;
        }
    }
}
