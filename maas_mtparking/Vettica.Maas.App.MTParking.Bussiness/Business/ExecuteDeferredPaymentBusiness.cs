using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;
using Vettica.Maas.App.MTParking.Infrastructure.Services;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class ExecuteDeferredPaymentBusiness : IExecuteDeferredPaymentBusiness
    {
        private readonly PWEndPointUrlSettings _pwEndPointUrlSettings;
        private readonly IMaasHttpRequestService _maasHttpRequestService;
        private readonly OrchestratorEndPointUrlSettings _orchestratorEndPointUrlSettings;
        public ExecuteDeferredPaymentBusiness(PWEndPointUrlSettings pwEndPointUrlSettings,
                                              IMaasHttpRequestService maasHttpRequestService,
                                              OrchestratorEndPointUrlSettings orchestratorEndPointUrlSettings)
        {
            this._pwEndPointUrlSettings = pwEndPointUrlSettings;
            this._maasHttpRequestService = maasHttpRequestService;
            this._orchestratorEndPointUrlSettings = orchestratorEndPointUrlSettings;
        }

        public async Task<PWExecuteDeferredPaymentResponseAppDto> ExecuteDeferredPaymentBusinessAsync(PWExecuteDeferredPaymentRequestAppDto model)
        {
            var url = this._orchestratorEndPointUrlSettings.UrlBase + this._orchestratorEndPointUrlSettings.ExecuteDeferredPayment;
            var json_content = JsonConvert.SerializeObject(model);

            var response = await this._maasHttpRequestService.Post<PWExecuteDeferredPaymentResponseAppDto>(url, json_content);

            return response;
        }
    }
}
