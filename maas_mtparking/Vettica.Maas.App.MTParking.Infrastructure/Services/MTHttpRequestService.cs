using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Reflection.Metadata;
using System.Text;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Infrastructure.Services
{
    public class MTHttpRequestService : IMTHttpRequestService
    {
        private readonly MTAuthSettings _mTAuthSettings;
        private readonly HttpClient _httpClient;
        private readonly ILogger<MTHttpRequestService> _logger;
        public MTHttpRequestService(MTAuthSettings mTAuthSettings, 
                                    HttpClient httpClient,
                                    ILogger<MTHttpRequestService> logger)
        {
            this._mTAuthSettings = mTAuthSettings;
            this._httpClient = httpClient;
            this._logger = logger;
        }

        public async Task<TOutput> PostHttpRequestApiParking<TInput, TOutput>(string url, TInput model) where TOutput : CommonPropertyResponseDto, new()
        {
            TOutput responseModel = new TOutput();
            var respuesta = string.Empty;

            var content = model != null ? JsonConvert.SerializeObject(model) : string.Empty;
           
                SetCommonHeaders(this._httpClient);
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

        public async Task<TOutput> DeleteHttpRequestApiParking<TInput, TOutput>(string url, TInput model) where TOutput : CommonPropertyResponseDto, new()
        {
            TOutput responseModel = new TOutput();
            string respuesta = string.Empty;

           
                SetCommonHeaders(this._httpClient);
                Uri urlRequest = new Uri(url, UriKind.Absolute);

                HttpResponseMessage response = await this._httpClient.DeleteAsync(urlRequest);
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

        public async Task<TOutput> PatchHttpRequestApiParking<TInput, TOutput>(string url, TInput model) where TOutput : CommonPropertyResponseDto, new()
        {
            TOutput responseModel = new TOutput();
            string respuesta = string.Empty;

            var content = JsonConvert.SerializeObject(model);
           
                SetCommonHeaders(this._httpClient);
                Uri urlRequest = new Uri(url, UriKind.Absolute);
                HttpRequestMessage request = new HttpRequestMessage
                {
                    Method = new HttpMethod("PATCH"),
                    RequestUri = urlRequest,
                    Content = new StringContent(content, Encoding.UTF8, "application/json")
                };

                HttpResponseMessage response = await this._httpClient.SendAsync(request);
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

        public async Task<TOutput> GetHttpRequestApiParking<TOutput>(string url) where TOutput : CommonPropertyResponseDto, new()
        {
            TOutput responseModel = new TOutput();
            var respuesta = string.Empty;

          
                SetCommonHeaders(this._httpClient);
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

        private HttpClient SetCommonHeaders(HttpClient client)
        {
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.TryAddWithoutValidation("api-key", this._mTAuthSettings.ApiKey);
            client.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/json");
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            return client;
        }

    }
}
