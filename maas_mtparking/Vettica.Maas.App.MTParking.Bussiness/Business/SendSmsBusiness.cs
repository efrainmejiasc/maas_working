using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Dtos.Request;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class SendSmsBusiness : ISendSmsBusiness
    {
        private readonly IMaasHttpRequestService _maasHttpRequestService;
        private readonly OrchestratorEndPointUrlSettings _orchestratorEndPointUrlSettings;
        public SendSmsBusiness(IMaasHttpRequestService maasHttpRequestService,
                              OrchestratorEndPointUrlSettings orchestratorEndPointUrlSettings)
        {
            this._maasHttpRequestService = maasHttpRequestService;
            this._orchestratorEndPointUrlSettings = orchestratorEndPointUrlSettings;
        }

        public async Task<SendSmsResponseDto> SendSmsAsync(SendSmsRequestDto model)
        {
            var json_content = JsonConvert.SerializeObject(model);
            var url = this._orchestratorEndPointUrlSettings.UrlBase + this._orchestratorEndPointUrlSettings.SendSms;
            var response = await this._maasHttpRequestService.PostCommonAsync<SendSmsRequestDto,SendSmsResponseDto>(url, json_content);
            if (response.httpCode == 200)
                 Console.WriteLine($"SendSms:  {json_content}");

            return response;
        }
    }
}
