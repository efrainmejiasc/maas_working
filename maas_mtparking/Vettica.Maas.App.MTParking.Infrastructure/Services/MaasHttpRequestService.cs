using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Vettica.Maas.App.MTParking.Common.ObservabilityLogs;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Infrastructure.Services
{
    public class MaasHttpRequestService : IMaasHttpRequestService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<MaasHttpRequestService> _logger;

        public MaasHttpRequestService(HttpClient httpClient, ILogger<MaasHttpRequestService> logger)
        {
            this._httpClient = httpClient;
            this._logger = logger;
        }

        public async Task<T> Get<T>(string url) where T : new()
        {
            var responseModel = new T();
            var strResponse = string.Empty;

            this._httpClient.DefaultRequestHeaders.Accept.Clear();
            this._httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var response = await this._httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                strResponse = await response.Content.ReadAsStringAsync();
                responseModel = JsonConvert.DeserializeObject<T>(strResponse) ?? new T();

            }
            else
            {
                strResponse = await response.Content.ReadAsStringAsync();
                responseModel = Activator.CreateInstance<T>();
                responseModel = JsonConvert.DeserializeObject<T>(strResponse) ?? new T();

            }



            return responseModel;
        }

        public async Task<T> Post<T>(string url, string json_content = "") where T : new()
        {
            var responseModel = new T();
            var strResponse = string.Empty;
            this._httpClient.DefaultRequestHeaders.Accept.Clear();
            this._httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var response = await this._httpClient.PostAsync(url, new StringContent(json_content, Encoding.UTF8, "application/json"));
            if (response.IsSuccessStatusCode)
            {
                strResponse = await response.Content.ReadAsStringAsync();
                responseModel = JsonConvert.DeserializeObject<T>(strResponse) ?? new T();

                if (responseModel is CommonPropertyResponseDto commonResponse)
                    commonResponse.httpCode= (int)response.StatusCode;

            }
            else
            {
                strResponse = await response.Content.ReadAsStringAsync();
                responseModel = Activator.CreateInstance<T>();
                responseModel = JsonConvert.DeserializeObject<T>(strResponse) ?? new T();


                if (responseModel is CommonPropertyResponseDto commonResponse)
                {
                    commonResponse.httpCode = (int)response.StatusCode;
                    commonResponse.moreInformation = strResponse;
                }
            }


            return responseModel;
        }


        public async Task<TOutput> PostCommonAsync<TInput, TOutput>(string url, string json_content) where TOutput : CommonPropertyResponseDto, new()
        {
            TOutput responseModel = new TOutput();
            var respuesta = string.Empty;

            this._httpClient.DefaultRequestHeaders.Accept.Clear();
            this._httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            Uri urlRequest = new Uri(url, UriKind.Absolute);
            HttpResponseMessage response = await this._httpClient.PostAsync(urlRequest, new StringContent(json_content, Encoding.UTF8, "application/json"));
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
    }
}
