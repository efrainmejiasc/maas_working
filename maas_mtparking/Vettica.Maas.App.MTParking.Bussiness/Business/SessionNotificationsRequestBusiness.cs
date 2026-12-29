using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class SessionNotificationsRequestBusiness : ISessionNotificationsRequestBusiness
    {

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IRetrieveNameAllyApiKey _retrieveNameAllyApiKey;
        public SessionNotificationsRequestBusiness(IHttpContextAccessor _httpContextAccessor,
                                                   IAplicationRepository aplicationRepository,
                                                   IRetrieveNameAllyApiKey retrieveNameAllyApiKey)
        {
            this._httpContextAccessor = _httpContextAccessor;
            this._aplicationRepository = aplicationRepository;
            this._retrieveNameAllyApiKey = retrieveNameAllyApiKey;
        }

        public async Task<bool> SessionNotificationsRequestBusinessAsync(string url, string payload)
        {
            var api_key = this._httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var model = new MTNotificationSessionRequest
            {
                Url = url,
                Payload = payload,
                CreateDate = Utilities.TimeColombia(),
                Ally = this._retrieveNameAllyApiKey.GetApiKeyNameAlly(api_key)
            };

            await this._aplicationRepository.InsertAsync(model);
            return true;
        }
    }
}
