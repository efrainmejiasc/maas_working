using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;


namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public class CustomerBlockBusiness : ICustomerBlockBusiness
    {
        private readonly OrchestratorEndPointUrlSettings _orchestratorEndPointUrlSettings;
        private readonly IMaasHttpRequestService _maasHttpRequestService;
        public CustomerBlockBusiness(IMaasHttpRequestService maasHttpRequestService,
                                      OrchestratorEndPointUrlSettings orchestratorEndPointUrlSettings)
        {
            this._maasHttpRequestService = maasHttpRequestService;
            this._orchestratorEndPointUrlSettings = orchestratorEndPointUrlSettings;
        }

        public async Task<CustomerBlockResponseDto> CustomerBlockAsync(CustomerBlockRequestDto model)
        {
            var json_content = JsonConvert.SerializeObject(model);
            var url = this._orchestratorEndPointUrlSettings.UrlBase + this._orchestratorEndPointUrlSettings.CustomerBlock;
            var response = await this._maasHttpRequestService.PostCommonAsync<CustomerBlockResponseDto, CustomerBlockResponseDto>(url, json_content);

            if (response.httpCode >= 400)
                return response;

            if (!string.IsNullOrEmpty(response.objJson))
                response.data = JsonConvert.DeserializeObject<CustomerBlockResponse>(response.objJson);

            return response;
        }

    }
}
