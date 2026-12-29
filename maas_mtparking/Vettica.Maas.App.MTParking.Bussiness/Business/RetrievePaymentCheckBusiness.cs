using AutoMapper;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Security.Claims;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class RetrievePaymentCheckBusiness : IRetrievePaymentCheckBusiness
    {
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly MTEndPointUrlSettings _mtEndPointUrlSettings;
        private readonly IMTHttpRequestService _mtHttpRequestService;

        public RetrievePaymentCheckBusiness(IMapper mapper,
                                            IHttpContextAccessor httpContextAccessor,
                                            IMTHttpRequestService mtHttpRequestService,
                                            MTEndPointUrlSettings mtEndPointUrlSettings)
        {
            this._mapper = mapper;
            this._httpContextAccessor = httpContextAccessor;
            this._mtHttpRequestService = mtHttpRequestService;
            this._mtEndPointUrlSettings = mtEndPointUrlSettings;
        }

        public async Task<RetrievePaymentCheckResponseDto> RetrievePaymentCheckBusinessAsync(string assignedRightId)
        {
            var api_key = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var url = this._mtEndPointUrlSettings.UrlBase + this._mtEndPointUrlSettings.PaymentCheck + assignedRightId;

            var objRetrievePayment = await this._mtHttpRequestService.GetHttpRequestApiParking<RetrievePaymentCheckResponseDto>(url);

            if (objRetrievePayment.httpCode >= 200 && objRetrievePayment.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objRetrievePayment.objJson))
                    objRetrievePayment.data = JsonConvert.DeserializeObject<RetrievePaymentCheckResponse>(objRetrievePayment.objJson);
                else
                    objRetrievePayment.moreInformation = "Mitte respondio OK, pero sin datos";
            }

            return objRetrievePayment;
        }

    }
}
