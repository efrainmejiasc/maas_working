using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Infrastructure.Services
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
            HttpStatusCode code;

            this._httpClient.DefaultRequestHeaders.Accept.Clear();
            this._httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var response = await this._httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                strResponse = await response.Content.ReadAsStringAsync();
                responseModel = JsonConvert.DeserializeObject<T>(strResponse) ?? new T();
                code = response.StatusCode;
            }
            else
            {
                strResponse = await response.Content.ReadAsStringAsync();
                responseModel = Activator.CreateInstance<T>();
                responseModel = JsonConvert.DeserializeObject<T>(strResponse) ?? new T();
                code = response.StatusCode;
            }



            return responseModel;
        }

        public async Task<T> Post<T>(string url, string json_content = "") where T : new()
        {
            var responseModel = new T();
            var strResponse = string.Empty;
            HttpStatusCode code;

            this._httpClient.DefaultRequestHeaders.Accept.Clear();
            this._httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var response = await this._httpClient.PostAsync(url, new StringContent(json_content, Encoding.UTF8, "application/json"));
            if (response.IsSuccessStatusCode)
            {
                strResponse = await response.Content.ReadAsStringAsync();
                responseModel = JsonConvert.DeserializeObject<T>(strResponse) ?? new T();
                code = response.StatusCode;
            }
            else
            {
                strResponse = await response.Content.ReadAsStringAsync();
                responseModel = Activator.CreateInstance<T>();
                responseModel = JsonConvert.DeserializeObject<T>(strResponse) ?? new T();
                code = response.StatusCode;
            }


            return responseModel;
        }


        public async Task<T> PostCommonPropertyAsync<T>(string url, string json_content) where T : CommonPropertyResponseDto, new()
        {
            var responseModel = new T();
            var respuesta = string.Empty;

            this._httpClient.DefaultRequestHeaders.Accept.Clear();
            this._httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var response = await this._httpClient.PostAsync(url, new StringContent(json_content, Encoding.UTF8, "application/json"));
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
                responseModel.httpMessage = respuesta;
                responseModel.statusRequest = false;
            }


            return responseModel;
        }

    }
}
