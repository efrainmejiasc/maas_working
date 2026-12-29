using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Infrastructure.Services
{
    public class BankColombiaAuthRequestService : IBankColombiaAuthRequestService
    {
        private readonly BankColombiaCredentialsSettings _bankColombiaCredentialsSettings;
        private readonly BankColombiaAuthUrlsSettings _bankColombiaUrlsSettings;
        private readonly ILogger<BankColombiaAuthRequestService> _logger;

        public BankColombiaAuthRequestService(IOptions<BankColombiaCredentialsSettings> bankColombiaCredentialsSettings, 
                                       BankColombiaAuthUrlsSettings bankColombiaUrlsSettings,
                                       ILogger<BankColombiaAuthRequestService> logger)
        {
            this._bankColombiaCredentialsSettings = bankColombiaCredentialsSettings.Value;
            this._bankColombiaUrlsSettings = bankColombiaUrlsSettings;
            _logger = logger;
        }

        public async Task<BankCoTokenResponseDto> GetAccessTokenAuthBankColombia(string scope)
        {

            _logger.LogInformation($"Url: {_bankColombiaUrlsSettings.Url + _bankColombiaUrlsSettings.UrlAutenticationBankColombia}");
            string respuesta = string.Empty;
            using (HttpClient client = new HttpClient())
            {
                byte[] byteArray = Encoding.UTF8.GetBytes(this._bankColombiaCredentialsSettings.Client_Id + ":" + this._bankColombiaCredentialsSettings.Client_Secret);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
                Uri url = new Uri(this._bankColombiaUrlsSettings.Url + this._bankColombiaUrlsSettings.UrlAutenticationBankColombia, UriKind.Absolute);
                List<KeyValuePair<string, string>> formData = new List<KeyValuePair<string, string>>();
                formData.Add(new KeyValuePair<string, string>("grant_type", this._bankColombiaCredentialsSettings.Grant_Type));
                formData.Add(new KeyValuePair<string, string>("scope", scope));
                HttpContent content = new FormUrlEncodedContent(formData);
                HttpResponseMessage response = await client.PostAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    respuesta = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<BankCoTokenResponseDto>(respuesta);
                }
                else
                {
                    respuesta = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("ERROR AUTH BANKCO: " + respuesta);
                }

            }
            return null;
        }
    }
}
