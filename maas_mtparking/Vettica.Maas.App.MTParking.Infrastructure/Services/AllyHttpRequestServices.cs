using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Infrastructure.Services
{
    public class AllyHttpRequestServices : IAllyHttpRequestServices
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AllyHttpRequestServices> _logger;
        public AllyHttpRequestServices(HttpClient httpClient, ILogger<AllyHttpRequestServices> logger)
        {
            this._httpClient = httpClient;
            this._logger = logger;
        }

        public async Task<TOutput> GetAsync<TOutput>(string url, string bearerToken = "") where TOutput : CommonPropertyResponseDto, new()
        {
            var responseModel = new TOutput();
            var respuesta = string.Empty;

            this._httpClient.DefaultRequestHeaders.Accept.Clear();
            this._httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            if (!string.IsNullOrEmpty(bearerToken))
                this._httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

            this._httpClient.DefaultRequestHeaders.Accept.Clear();
            this._httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            if (!string.IsNullOrEmpty(bearerToken))
                this._httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

            Uri urlRequest = new Uri(url, UriKind.Absolute);
            HttpResponseMessage response = await this._httpClient.GetAsync(urlRequest);
            if (response.IsSuccessStatusCode)
            {
                respuesta = await response.Content.ReadAsStringAsync();
                responseModel.objJson = respuesta;
                responseModel.httpCode = (int)response.StatusCode;
                responseModel.statusRequest = true;
            }
            else
            {
                respuesta = await response.Content.ReadAsStringAsync();
                responseModel.objJson = respuesta;
                responseModel.httpCode = (int)response.StatusCode;
                responseModel.moreInformation = respuesta;
                responseModel.statusRequest = false;
            }



            return responseModel;
        }



        public async Task<TOutput> PostAsync<TOutput>(string url, string content = "", string bearerToken = "") where TOutput : CommonPropertyResponseDto, new()
        {
            var responseModel = new TOutput();
            var respuesta = string.Empty;
 
            this._httpClient.DefaultRequestHeaders.Accept.Clear();
            this._httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            if (!string.IsNullOrEmpty(bearerToken))
                this._httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

            Uri urlRequest = new Uri(url, UriKind.Absolute);
            HttpResponseMessage response = await this._httpClient.PostAsync(urlRequest, new StringContent(content, Encoding.UTF8, "application/json"));
            if (response.IsSuccessStatusCode)
            {
                respuesta = await response.Content.ReadAsStringAsync();
                responseModel.objJson = respuesta;
                responseModel.httpCode = (int)response.StatusCode;
                responseModel.statusRequest = true;
            }
            else
            {
                respuesta = await response.Content.ReadAsStringAsync();
                responseModel.objJson = respuesta;
                responseModel.httpCode = (int)response.StatusCode;
                responseModel.moreInformation = respuesta;
                responseModel.statusRequest = false;
            }


            return responseModel;
        }


        public async Task<ICAuthorizationTokenResponseDto> AuthenticateIncomelecAsync(string url, string username, string password)
        {
            var responseContent = new ICAuthorizationTokenResponseDto();
            var requestBody = JsonConvert.SerializeObject(new ICRetrieveAuhtorizationTokenRequestDto { username = username, password = password });

            this._httpClient.DefaultRequestHeaders.Accept.Clear();
            this._httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            HttpResponseMessage response = await this._httpClient.PostAsync(url, new StringContent(requestBody, Encoding.UTF8, "application/json"));
            if (response.IsSuccessStatusCode)
            {
                responseContent.objJson = await response.Content.ReadAsStringAsync();
                responseContent.httpCode = (int)response.StatusCode;
                responseContent.statusRequest = true;
            }
            else
            {
                responseContent.objJson = await response.Content.ReadAsStringAsync();
                responseContent.httpCode = (int)response.StatusCode;
                responseContent.statusRequest = false;
            }


            return responseContent;
        }
    }
}
