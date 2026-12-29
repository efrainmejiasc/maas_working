using Newtonsoft.Json;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class MTCreateOnDemandQuotePaymentBusiness : IMTCreateOnDemandQuotePaymentBusiness
    {
        private readonly MTEndPointUrlSettings _mtEndPointUrlSettings;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IMaasHttpRequestService _maasHttpRequestService;

        public MTCreateOnDemandQuotePaymentBusiness(MTEndPointUrlSettings mtEndPointUrlSettings,
                                                    IAplicationRepository aplicationRepository,
                                                    IMaasHttpRequestService maasHttpRequestService)
        {
            this._mtEndPointUrlSettings = mtEndPointUrlSettings;
            this._aplicationRepository = aplicationRepository;
            this._maasHttpRequestService = maasHttpRequestService;
        }

        public async Task<MTSendNotificationPaymentOnDemandResponseDto> CreateOnDemandQuotePaymentAsync(MTSendNotificationPaymentOnDemandRequestDto model)
        {
            var json_content = JsonConvert.SerializeObject(model);
            var url_request = this._mtEndPointUrlSettings.UrlBase + this._mtEndPointUrlSettings.CreateOnDemandQuotePayment;

            var response = await this._maasHttpRequestService.PostCommonPropertyAsync<MTSendNotificationPaymentOnDemandResponseDto>(url_request, json_content);
            if (response.httpCode >= 200 && response.httpCode <= 299)
            {

            }

            return response;
        }

    }
}
