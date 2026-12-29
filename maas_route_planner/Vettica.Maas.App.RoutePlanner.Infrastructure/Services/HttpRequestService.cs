using DnsClient.Internal;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using Vettica.Maas.App.RoutePlanner.Common.Application;
using Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;
using Vettica.Maas.App.RoutePlanner.Infrastructure.IServices;

namespace Vettica.Maas.App.RoutePlanner.Infrastructure.Services
{
    public class HttpRequestService : IHttpRequestService
    {
        private readonly HafasAuthSettings _hafasAuthSettings;
        private readonly ILogger<HttpRequestService> _logger;

        public HttpRequestService(
            HafasAuthSettings hafasAuthSettings,
            ILogger<HttpRequestService> logger)
        {
            _hafasAuthSettings = hafasAuthSettings;
            _logger = logger;
        }

        public async Task<TOutput> Post<TOutput>(string url, string json_content = "") where TOutput : CommonPropertyResponseDto, new()
        {
            var responseModel = new TOutput();
            using (var client = new HttpClient())
            {
                SetCommonHeaders(client);

                try
                {
                    var content = new StringContent(json_content, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(url, content);
                    var strResponse = await response.Content.ReadAsStringAsync();

                    ProcessResponse(url, "POST", response, strResponse, responseModel);
                }
                catch (Exception ex)
                {
                    HandleException(url, "POST", ex, responseModel);
                }
            }

            return responseModel;
        }

        public async Task<TOutput> Get<TOutput>(string url) where TOutput : CommonPropertyResponseDto, new()
        {
            var responseModel = new TOutput();

            using (var client = new HttpClient())
            {
                SetCommonHeaders(client);

                try
                {
                    var response = await client.GetAsync(url);
                    var strResponse = await response.Content.ReadAsStringAsync();

                    ProcessResponse(url, "GET", response, strResponse, responseModel);
                }
                catch (Exception ex)
                {
                    HandleException(url, "GET", ex, responseModel);
                }
            }

            return responseModel;
        }

        public async Task<TOutput> GetInformation<TOutput>(string url, string accessId) where TOutput : CommonPropertyResponseDto, new()
        {
            var responseModel = new TOutput();

            using (var client = new HttpClient())
            {
                try
                {
                    var request = new HttpRequestMessage(HttpMethod.Get, url);
                    SetCommonHeadersInformation(request, accessId);

                    var response = await client.SendAsync(request);
                    var strResponse = await response.Content.ReadAsStringAsync();

                    ProcessResponse(url, "GET_INFO", response, strResponse, responseModel);
                }
                catch (Exception ex)
                {
                    HandleException(url, "GET_INFO", ex, responseModel);
                }
            }

            return responseModel;
        }

        #region Private Helpers

        private void SetCommonHeaders(HttpClient client)
        {

            client.DefaultRequestHeaders.Accept.Clear();
            if (!string.IsNullOrEmpty(_hafasAuthSettings.HafasApiKey))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _hafasAuthSettings.HafasApiKey);
            }
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        private void SetCommonHeadersInformation(HttpRequestMessage request, string accessId)
        {
            request.Headers.Clear();
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessId);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }


        private void ProcessResponse<TOutput>(string url, string method, HttpResponseMessage response, string strResponse, TOutput responseModel)
            where TOutput : CommonPropertyResponseDto, new()
        {
            int statusCode = (int)response.StatusCode;
            bool isSuccess = response.IsSuccessStatusCode;

            responseModel.httpCode = statusCode;
            // Asignamos el string directo. CloudWatch lo procesará mejor si no lo manipulamos excesivamente.
            responseModel.objJson = strResponse;
            responseModel.statusRequest = isSuccess;

            if (!IsNotResultError(strResponse, this._logger, out int httpCode))
            {
                responseModel.statusRequest = false;
                responseModel.httpCode = httpCode;
            }

            // Lógica de Logging Estructurado
            if (isSuccess)
            {
                // Éxito: Logueamos metadata básica para no saturar CloudWatch
                var logData = new
                {
                    Url = url,
                    Method = method,
                    ResponseLength = strResponse?.Length ?? 0
                };
                _logger.ApiLog(statusCode, $"HttpRequestService/{method}", "External API Success", logData);
            }
            else
            {
                // Error: Logueamos el cuerpo para depuración
                responseModel.moreInformation = strResponse;
                _logger.ApiLog(statusCode, $"HttpRequestService/{method}", "External API Error", new { Url = url, ErrorBody = strResponse });
            }
        }

        private void HandleException<TOutput>(string url, string method, Exception ex, TOutput responseModel)
             where TOutput : CommonPropertyResponseDto, new()
        {
            responseModel.httpCode = 500;
            responseModel.statusRequest = false;
            responseModel.moreInformation = ex.Message;

            // Logueamos la excepción completa con StackTrace
            _logger.ApiLog(500, $"HttpRequestService/{method}", "HTTP Client Exception", new { Url = url }, ex);
        }



        public static bool IsNotResultError(string jsonResponse, Microsoft.Extensions.Logging.ILogger logger, out int statusCode)
        {
            if (string.IsNullOrWhiteSpace(jsonResponse))
            {
                statusCode = 400;
                logger.ApiLog(
                    statusCode: statusCode,
                    context: "HafasService/IsNotResultError",
                    message: "jsonResponse vacío o nulo",
                    data: new { RawResponse = jsonResponse }
                );
                return false;
            }

            ErrorResponse errorResponse;
            try
            {
                errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(jsonResponse);
            }
            catch
            {
                statusCode = 500;
                logger.ApiLog(
                    statusCode: statusCode,
                    context: "HafasService/IsNotResultError",
                    message: "Error al deserializar ErrorResponse",
                    data: new { RawResponse = jsonResponse }
                );
                return false;
            }

            var result = string.IsNullOrWhiteSpace(errorResponse.errorCode) &&
                         string.IsNullOrWhiteSpace(errorResponse.errorText) &&
                         string.IsNullOrWhiteSpace(errorResponse.internalErrorCode);

            if (!result)
            {
                statusCode = 400;
                logger.ApiLog(
                    statusCode: statusCode,
                    context: "HafasService/IsNotResultError",
                    message: "HAFAS: error estructurado detectado",
                    data: new
                    {
                        errorCode = errorResponse.errorCode,
                        errorText = errorResponse.errorText,
                        internalErrorCode = errorResponse.internalErrorCode,
                        RawResponse = jsonResponse
                    }
                );
            }
            else
            {
                statusCode = 200; // Éxito
            }

            return result;
        }

        private class ErrorResponse
    {
        public string serverVersion { get; set; }
        public string dialectVersion { get; set; }
        public string errorCode { get; set; }
        public string errorText { get; set; }
        public string internalErrorCode { get; set; }
        public string internalErrorText { get; set; }
        public string internalErrorTextOut { get; set; }
        public string requestId { get; set; }
    }


    #endregion
}
}