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
    public class DeleteAutomaticAccessBusiness : IDeleteAutomaticAccessBusiness
    {
        private readonly MTEndPointUrlSettings _mtEndPointUrlSettings;
        private readonly IMTHttpRequestService _mtHttpRequestService;
        private readonly IAplicationRepository _aplicationRepository;

        public DeleteAutomaticAccessBusiness(IMTHttpRequestService mtHttpRequestService,
                                             IAplicationRepository aplicationRepository,
                                             MTEndPointUrlSettings mtEndPointUrlSettings)
        {
            this._mtHttpRequestService = mtHttpRequestService;
            this._mtEndPointUrlSettings = mtEndPointUrlSettings;
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<DeleteAutomaticAccessResponseDto> DeleteAutomaticAccessBusinessAsync(DeleteAutomaticAccessRequestAppDto model)
        {
            var customer = await this._aplicationRepository.CustomerByCognitoUserId(model.cognitoUserId);
            if (customer == null)
            {
                return new DeleteAutomaticAccessResponseDto
                {
                    statusRequest = false,
                    httpCode = 404,
                    moreInformation = "Customer no encontrado con CUI: "
                };
            }
            model.customerId = customer.CustomerId;

            var url = string.Format(this._mtEndPointUrlSettings.UrlBase + this._mtEndPointUrlSettings.DeleteAutomaticAccess, model.customerId, model.placeId);
            var objDeleteAutomaticAccess = await this._mtHttpRequestService.DeleteHttpRequestApiParking<DeleteAutomaticAccessRequestDto, DeleteAutomaticAccessResponseDto>(url, null);

            if (objDeleteAutomaticAccess.httpCode >= 200 && objDeleteAutomaticAccess.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objDeleteAutomaticAccess.objJson))
                    objDeleteAutomaticAccess.data = JsonConvert.DeserializeObject<DeleteAutomaticAccessResponse>(objDeleteAutomaticAccess.objJson);
                else
                    objDeleteAutomaticAccess.moreInformation = "Mitte respondio OK, pero sin datos";
            }

            return objDeleteAutomaticAccess;
        }
    }
}
