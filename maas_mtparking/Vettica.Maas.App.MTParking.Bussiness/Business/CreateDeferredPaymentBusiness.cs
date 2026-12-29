using MassTransit.Logging;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Common.ObservabilityLogs;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public  class CreateDeferredPaymentBusiness : ICreateDeferredPaymentBusiness
    {
        private readonly PWEndPointUrlSettings _pwEndPointUrlSettings;
        private readonly IMaasHttpRequestService _maasHttpRequestService;
        private readonly OrchestratorEndPointUrlSettings _orchestratorEndPointUrlSettings;
        private readonly IGetCardsClientBusiness _getCardsClientBusiness;
        public CreateDeferredPaymentBusiness(PWEndPointUrlSettings pwEndPointUrlSettings,
                                              IMaasHttpRequestService maasHttpRequestService,
                                              IGetCardsClientBusiness getCardsClientBusiness,
                                              OrchestratorEndPointUrlSettings orchestratorEndPointUrlSettings)
        {
            this._pwEndPointUrlSettings = pwEndPointUrlSettings;
            this._maasHttpRequestService = maasHttpRequestService;
            this._getCardsClientBusiness = getCardsClientBusiness;
            this._orchestratorEndPointUrlSettings = orchestratorEndPointUrlSettings;
        }

        public async Task<PWCreateDeferredPaymentAppResponseDto> CreateDeferredPaymentBusinessAsync(PWCreateDeferredPaymentRequestAppDto model)
        {
            var cardToDeferrred = await this._getCardsClientBusiness.GetCardsClientBusinessAsync(model.cognitoUserId,"c");
            if (cardToDeferrred == null)
                return null;

            model.pwCustomerCardId = cardToDeferrred.pwCustomerCardId;
            model.moduleName = "Parking";
            model.additionalData = "Pago de parqueadero";
            model.ip = Utilities.RandomColombiaBogotaIPv4();

            var url = this._orchestratorEndPointUrlSettings.UrlBase + this._orchestratorEndPointUrlSettings.CreateDeferredPayment;
            var json_content = JsonConvert.SerializeObject(model);
            var response = await  this._maasHttpRequestService.Post<PWCreateDeferredPaymentAppResponseDto>(url, json_content);
            if(response == null || response.httpCode != 200)
                return null;

            return response;
        }
    }
}
