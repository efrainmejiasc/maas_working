using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Text;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;


namespace Vettica.Maas.App.PWPaymentsCard.Infrastructure.Services
{
    public class PWHttpRequestService : IPWHttpRequestService
    {
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly PWAuthSettings _pWAuthSettings;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly HttpClient _httpClient;
        private readonly ILogger<PWHttpRequestService> _logger;
        public PWHttpRequestService(PWAuthSettings settings,
                                    PWEndPointUrlSettings endPointUrlSettings,
                                    IAplicationRepository aplicationRepository,
                                    HttpClient httpClient,
                                    ILogger<PWHttpRequestService> logger)
        {
            this._pWAuthSettings = settings;
            this._endPointUrlSettings = endPointUrlSettings;
            this._aplicationRepository = aplicationRepository;
            this._httpClient = httpClient;
            this._logger = logger;
        }

        public async Task<TOutput> PostHttpRequestApiTc<TInput, TOutput>(string url, TInput model, string userId = "") where TOutput : CommonPropertyResponseDto, new()
        {
            var responseModel = new TOutput(); // Crear una nueva instancia de TOutput
            var respuesta = string.Empty;

            var content = JsonConvert.SerializeObject(model);
            SetCommonHeaders(this._httpClient);
            url = this._endPointUrlSettings.UrlBase + url;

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
                responseModel.httpMessage = respuesta;
                responseModel.statusRequest = false;
                await SavedTransactionFailedAsync(url + " : " + content, ((int)response.StatusCode).ToString(), respuesta, userId);
            }

            return responseModel;
        }


        public async Task<TOutput> GetHttpRequestApiTc<TOutput>(string url, string userId = "") where TOutput : CommonPropertyResponseDto, new()
        {
            var responseModel = new TOutput(); // Crear una nueva instancia de TOutput
            var respuesta = string.Empty;

            SetCommonHeaders(this._httpClient);
            url = this._endPointUrlSettings.UrlBase + url;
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
                responseModel.httpMessage = respuesta;
                responseModel.statusRequest = false;
                await SavedTransactionFailedAsync(url, ((int)response.StatusCode).ToString(), respuesta, userId);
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


        private async Task SavedTransactionFailedAsync(string content, string statusCode, string response, string userId = "")
        {
            var transactionFailed = new PWRequestFailed()
            {
                Payload = ReplaceCardUuidInJson(content),
                PwHttpCodeResponse = statusCode,
                PwHttpResponseData = response,
                CreateDate = DateTime.Now,
                CognitoUserId = userId
            };

            await this._aplicationRepository.InsertAsync(transactionFailed);
        }

        private static string ReplaceCardUuidInJson(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Content cannot be null or empty", nameof(content));

            // Buscar la clave "card_uuid" con su valor correspondiente
            var searchPattern = "\"card_uuid\":";
            var startIndex = content.IndexOf(searchPattern, StringComparison.OrdinalIgnoreCase);

            // Si no se encuentra "card_uuid", devolver el JSON original
            if (startIndex == -1)
                return content;

            // Encontrar el inicio del valor después de "card_uuid":
            startIndex += searchPattern.Length;

            // Buscar el inicio y final del valor
            var firstQuoteIndex = content.IndexOf('"', startIndex);
            var secondQuoteIndex = content.IndexOf('"', firstQuoteIndex + 1);

            // Si no se encuentran las comillas, devolver el JSON original
            if (firstQuoteIndex == -1 || secondQuoteIndex == -1)
                return content;

            // Reemplazar el valor entre las comillas con una cadena vacía
            var updatedContent = content.Substring(0, firstQuoteIndex + 1)
                                + string.Empty
                                + content.Substring(secondQuoteIndex);

            return updatedContent;
        }


    }
}
