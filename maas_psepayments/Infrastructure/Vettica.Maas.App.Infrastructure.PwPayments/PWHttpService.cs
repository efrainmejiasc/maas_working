using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PsePayments.Core.Constants;
using Vettica.Maas.App.PsePayments.Core.DTOs.Response;
using Vettica.Maas.App.PsePayments.Core.Interfaces.PWService;

namespace Vettica.Maas.App.Infrastructure.PwPayments
{
    public class PWHttpService : IPWHttpService
    {
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly PWAuthSettings _pWAuthSettings;
        private readonly IHttpClientFactory _httpClientFactory;
        public PWHttpService(PWAuthSettings settings,
                      PWEndPointUrlSettings endPointUrlSettings,
                      IHttpClientFactory httpClientFactory)
        {
            this._pWAuthSettings = settings;
            this._endPointUrlSettings = endPointUrlSettings;
            this._httpClientFactory = httpClientFactory;
        }


        public async Task<TOutput> PostHttpRequestApi<TInput, TOutput>(string url, string model) where TOutput : CommonPropertyResponseDto, new()
        {
            var responseModel = new TOutput(); // Crear una nueva instancia de TOutput
            var respuesta = string.Empty;

            //var content = JsonConvert.SerializeObject(model);
            using (var client = _httpClientFactory.CreateClient("PWService"))
            {
                SetCommonHeaders(client);
                client.Timeout = TimeSpan.FromSeconds(150);
                url = this._endPointUrlSettings.UrlBase + url;
                Uri urlRequest = new Uri(url, UriKind.Absolute);
                HttpResponseMessage response = await client.PostAsync(urlRequest, new StringContent(model, Encoding.UTF8, "application/json"));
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
                    responseModel.moreInformation = respuesta;
                    //await SavedTransactionFailedAsync(url + " : " + content, ((int)response.StatusCode).ToString(), respuesta, userId);
                }
            }

            return responseModel;
        }

        public async Task<TOutput> GetHttpRequestApi<TOutput>(string url) where TOutput : CommonPropertyResponseDto, new()
        {
            var responseModel = new TOutput(); // Crear una nueva instancia de TOutput
            var respuesta = string.Empty;

            using (var client = _httpClientFactory.CreateClient("PWService"))
            {
                SetCommonHeaders(client);
                client.Timeout = TimeSpan.FromSeconds(150);
                url = this._endPointUrlSettings.UrlBase + url;
                Uri urlRequest = new Uri(url, UriKind.Absolute);
                HttpResponseMessage response = await client.GetAsync(urlRequest);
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
                    //await SavedTransactionFailedAsync(url, ((int)response.StatusCode).ToString(), respuesta, userId);
                }
            }

            return responseModel;
        }

        private HttpClient SetCommonHeaders(HttpClient client)
        {
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", this._pWAuthSettings.ApiKey);
            client.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/json");

            return client;
        }
    }
}