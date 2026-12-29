using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PsePayments.Core.DTOs.Response;
using Vettica.Maas.App.PsePayments.Core.DTOs.Request;
using Vettica.Maas.App.PsePayments.Core.Interfaces;
using System.Net.Http;
using Vettica.Maas.App.PsePayments.Core.Constants;

namespace Vettica.Maas.App.Infrastructure.Card
{
    public class CardTransactionBusiness : ICardTransactionBusiness
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public CardTransactionBusiness(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient CreateClient()
        {
            var _httpClient = _httpClientFactory.CreateClient("CardService");
            return _httpClient;
        }
        public async Task<CashInCardResponseDto> CashinCardAsync(CashinCardRequestDto model)
        {
            var result = string.Empty;
            var content = JsonConvert.SerializeObject(model);
            var responseRecharge = new CashInCardResponseDto();
            using (var client = CreateClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var response = await client.PostAsync(Variable.URL_CASHINCARD, new StringContent(content, Encoding.UTF8, "application/json"));
                if (response.IsSuccessStatusCode)
                {
                    result = await response.Content.ReadAsStringAsync();
                    responseRecharge = JsonConvert.DeserializeObject<CashInCardResponseDto>(result);
                }
                else
                {
                    result = await response.Content.ReadAsStringAsync();
                    responseRecharge.codeResponseHttp = (int)response.StatusCode;
                }
            }

            return responseRecharge;
        }

        public async Task<T> Post<T>(string url, string json_content = "") where T : new()
        {
            var responseModel = new T();
            var strResponse = string.Empty;
            using (var client = CreateClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var response = await client.PostAsync(url, new StringContent(json_content, Encoding.UTF8, "application/json"));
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
            }

            return responseModel;
        }

    }
}