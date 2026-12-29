using AutoMapper;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Bussiness.MapperProfile;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class SendNotificationPaymentBusiness : ISendNotificationPaymentBusiness
    {
        private readonly IMapperExplicit _mapperExplicit;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IRetrieveNameAllyApiKey _retrieveNameAllyApiKey;
        private readonly IAllyHttpRequestServices _allyHttpRequestServices;
        private readonly AllysEndpointUrlSettings _allysEndpointUrlSettings;
        private readonly ILogger<SendNotificationPaymentBusiness> _logger;

        public  SendNotificationPaymentBusiness(IMapperExplicit mapperExplicit,
                                                IAplicationRepository aplicationRepository,
                                                IRetrieveNameAllyApiKey retrieveNameAllyApiKey,
                                                IAllyHttpRequestServices allyHttpRequestServices,
                                                AllysEndpointUrlSettings allysEndpointUrlSettings,
                                                ILogger<SendNotificationPaymentBusiness> logger)
        {
            this._logger = logger;
            this._mapperExplicit = mapperExplicit;
            this._aplicationRepository = aplicationRepository;
            this._retrieveNameAllyApiKey = retrieveNameAllyApiKey;
            this._allyHttpRequestServices = allyHttpRequestServices;
            this._allysEndpointUrlSettings = allysEndpointUrlSettings;
        }

        public async Task<CommonPropertyResponseDto> SendNotificationPaymentBusinessAsync(string ally, string maasAppId,SendNotificationPaymentRequestDto model)
        {
            var lstAllys = this._retrieveNameAllyApiKey.GetAllyNames();
            var url = UrlSendNotificationPayment(ally,lstAllys);
            var json_content = MapperSendNotificationPayment(ally,lstAllys,model);
            var bearerToken = await GetAccessTokenAsync(ally, lstAllys);

            CommonPropertyResponseDto response;
            if (string.IsNullOrEmpty(bearerToken) && ally != lstAllys[2])
            {
                // != de MITTE
                response = new CommonPropertyResponseDto { httpCode = 401, moreInformation = $"SendNotificationPaymentBusiness: {ally}: No se pudo obtener el token" };
                this._logger.LogError(response.moreInformation);
            }
            else
                response = await this._allyHttpRequestServices.PostAsync<CommonPropertyResponseDto>(url, json_content, bearerToken);

            var mtPaymentOnDemandQuoute = this._mapperExplicit.CreateMTPaymentOnDemandQuote(model, response.moreInformation, response.httpCode, ally,maasAppId);

            mtPaymentOnDemandQuoute.CognitoUserId = string.IsNullOrEmpty(mtPaymentOnDemandQuoute.CognitoUserId) ?
                                                  (await GetParkingCustomer(model.data.credentials.localIdentifier, model.data.credentials.type))?.CognitoUserId 
                                                  : mtPaymentOnDemandQuoute.CognitoUserId;

            await this._aplicationRepository.InsertAsync(mtPaymentOnDemandQuoute);

            return response;
        }

        #region METODOS_PRIVADOS
        private string UrlSendNotificationPayment(string ally, List<string> allys)
        {
            var url = string.Empty;
            switch (ally)
            {
                case var _ when ally == allys[0]:
                    url = this._allysEndpointUrlSettings.UrlBaseAccessPark + this._allysEndpointUrlSettings.SendNotificationPaymentAccessPark;
                    break;
                case var _ when ally == allys[1]:
                    url = this._allysEndpointUrlSettings.UrlBaseIncomelec + this._allysEndpointUrlSettings.SendNotificationPaymentIncomelec;
                    break;
                case var _ when ally == allys[2]:
                    url = this._allysEndpointUrlSettings.UrlBaseMitte + this._allysEndpointUrlSettings.SendNotificationPaymentMitte;
                    break;
            }

            return url;
        }

        private string MapperSendNotificationPayment(string ally, List<string> allys, SendNotificationPaymentRequestDto model)
        {
            var json_content = string.Empty;
            switch (ally)
            {
                case var _ when ally == allys[0]:
                    json_content = JsonConvert.SerializeObject(this._mapperExplicit.ConvertToAccessParkNotification(model));
                    break;
                case var _ when ally == allys[1]:
                    json_content = JsonConvert.SerializeObject(this._mapperExplicit.ConvertToIncomelecNotification(model));
                    break;
                case var _ when ally == allys[2]:
                    json_content = JsonConvert.SerializeObject(this._mapperExplicit.ConvertToMitteNotification(model));
                    break;
            }

            return json_content;
        }

        private async Task<string> GetAccessTokenAsync(string ally, List<string> allys)
        {
            var token = string.Empty;
            switch (ally)
            {
                case var _ when ally == allys[0]:
                    token =  this._allysEndpointUrlSettings.AccessPark_TokenAcces;
                    break;
                case var _ when ally == allys[1]:
                  var  responseAuth = await this._allyHttpRequestServices.AuthenticateIncomelecAsync(this._allysEndpointUrlSettings.UrlBaseIncomelec + 
                                                                                                     this._allysEndpointUrlSettings.UrlAuthenticateIncomelec,
                                                                                                     this._allysEndpointUrlSettings.UsernameIncomelec,
                                                                                                     this._allysEndpointUrlSettings.PasswordIncomelec);
                    if (responseAuth.httpCode == 200)
                    {
                        var authorizationIncomelec = JsonConvert.DeserializeObject<ICAuthorizationTokenResponse>(responseAuth.objJson);
                        token = authorizationIncomelec?.token != null ? authorizationIncomelec?.token : string.Empty;
                    }
                    break;
                case var _ when ally == allys[2]:
                    token = string.Empty;
                    break;
            }

            return token;
        }

        private async Task<MTParkingCustomer> GetParkingCustomer (string localIdentifier, string credentialType) 
        {
            Expression<Func<MTParkingCustomer, bool>> ez = e => e.LocalIdentifier == localIdentifier && e.Type == credentialType;
            return await this._aplicationRepository.GetFirstOrDefaultAsync(ez);
        }

        #endregion
    }
}
