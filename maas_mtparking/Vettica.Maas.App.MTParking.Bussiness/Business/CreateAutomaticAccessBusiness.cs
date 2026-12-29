using Newtonsoft.Json;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Dtos.Request;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class CreateAutomaticAccessBusiness : ICreateAutomaticAccessBusiness
    {
        private readonly MTEndPointUrlSettings _mtEndPointUrlSettings;
        private readonly IMTHttpRequestService _mtHttpRequestService;
        private readonly IAplicationRepository _aplicationRepository;

        public CreateAutomaticAccessBusiness(IMTHttpRequestService mtHttpRequestService,
                                             IAplicationRepository aplicationRepository,
                                             MTEndPointUrlSettings mtEndPointUrlSettings)
        {
            this._mtHttpRequestService = mtHttpRequestService;
            this._mtEndPointUrlSettings = mtEndPointUrlSettings;
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<CreateAutomaticAccessResponseDto> CreateAutomaticAccessBusinessAsync(CreateAutomaticAccessRequestAppDto model)
        {
            var customer = await this._aplicationRepository.CustomerByCognitoUserId(model.cognitoUserId);
            if (customer == null)
            {
                return new CreateAutomaticAccessResponseDto
                {
                    statusRequest = false,
                    httpCode = 404,
                    moreInformation = "Customer no encontrado con CUI: "
                };
            }
            model.customerId = customer.CustomerId;

            var url = string.Format(this._mtEndPointUrlSettings.UrlBase + this._mtEndPointUrlSettings.CreateAutomaticAccess, model.customerId, model.placeId);
            var objCreateAutomaticAccess = await this._mtHttpRequestService.PostHttpRequestApiParking<CreateAutomaticAccessRequestDto, CreateAutomaticAccessResponseDto>(url, null);

            if (objCreateAutomaticAccess.httpCode >= 200 && objCreateAutomaticAccess.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objCreateAutomaticAccess.objJson))
                    objCreateAutomaticAccess.data = JsonConvert.DeserializeObject<CreateAutomaticAccessResponse>(objCreateAutomaticAccess.objJson);
                else
                    objCreateAutomaticAccess.moreInformation = "Mitte respondio OK, pero sin datos";
            }

            return objCreateAutomaticAccess;
        }

    }
}
