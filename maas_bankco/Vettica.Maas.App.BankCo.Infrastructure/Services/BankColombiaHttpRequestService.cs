using Amazon.Runtime;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Net;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using Vettica.Maas.App.BankCo.Constants;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;
using static System.Net.Mime.MediaTypeNames;

namespace Vettica.Maas.App.BankCo.Infrastructure.Services
{
    public class BankColombiaHttpRequestService : IBankColombiaHttpRequestService
    {
        private readonly BankColombiaCredentialsSettings _bankColombiaCredentialsSettings;
        private readonly BankColombiaHeadersRequestSettings _bankColombiaHeadersRequestSettings;
        private readonly ILogger<BankColombiaHttpRequestService> _logger;
        private readonly IBankCoProviderToApiService _bankCoProviderToApiService;
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly UuidSettings _uuidSettings;
        public BankColombiaHttpRequestService(IOptions<BankColombiaHeadersRequestSettings> bankColombiaHeadersRequestSettings,
                                              IOptions<BankColombiaCredentialsSettings> bankColombiaCredentialsSettings,
                                              IBankCoProviderToApiService bankCoProviderToApiService,
                                              ILogger<BankColombiaHttpRequestService> logger,
                                              IOptions<UuidSettings> uuidSettings,
                                              IBankCoUserWalletRepository bankCoUserWalletRepository)
        {
            this._logger = logger;
            this._uuidSettings = uuidSettings.Value;
            this._bankCoProviderToApiService = bankCoProviderToApiService;
            this._bankCoUserWalletRepository = bankCoUserWalletRepository;
            this._bankColombiaCredentialsSettings = bankColombiaCredentialsSettings.Value;
            this._bankColombiaHeadersRequestSettings = bankColombiaHeadersRequestSettings.Value;
        }

        #region GET
        public async Task<T> GetBankColombiaApiResponseWithHeaders<T>(string url, string access_token, string scope_header = "", string ip = "", string firmwareMobile = "") where T : CommonPropertyResponseDto
        {
            this._logger.LogInformation($"Url: {url}");
            var responseModel = default(T);
            var strResponse = string.Empty;
            HttpWebRequest client = (HttpWebRequest)WebRequest.Create(url);

            SetCommonGetHeaders(client, access_token, scope_header, ip, firmwareMobile);

            using (HttpWebResponse response = (HttpWebResponse)client.GetResponse())
            {
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    using (Stream responseStream = response.GetResponseStream())
                    {
                        using (StreamReader reader = new StreamReader(responseStream))
                        {
                            strResponse = await reader.ReadToEndAsync();
                            responseModel = JsonConvert.DeserializeObject<T>(strResponse);
                            responseModel.responseCode = (int)response.StatusCode;
                        }
                    }
                }
                else
                {
                    using (Stream responseStream = response.GetResponseStream())
                    {
                        using (StreamReader reader = new StreamReader(responseStream))
                        {
                            strResponse = await reader.ReadToEndAsync();
                            responseModel = Activator.CreateInstance<T>();
                            responseModel = JsonConvert.DeserializeObject<T>(strResponse);
                            responseModel.responseCode = (int)response.StatusCode;
                            responseModel.httpMessage = strResponse;

                            var input = new
                            {
                                url = url,
                                access_token = access_token,
                                scope_header = scope_header
                            };

                            responseModel.moreInformation = JsonConvert.SerializeObject(input);
                        }
                    }

                }
            }

            return responseModel;
        }

        private HttpWebRequest SetCommonGetHeaders(HttpWebRequest client, string access_token, string scope_header = "", string ip = "", string firmwareMobile = "")
        {
            client.Method = "GET";
            client.Headers.Add("Authorization", "Bearer " + access_token);
            client.ContentType = this._bankColombiaHeadersRequestSettings.Accept;
            client.Accept = this._bankColombiaHeadersRequestSettings.AcceptBankCo;
            client.Headers.Add("deviceId", GenerateUuidV5(firmwareMobile).ToString());
            client.Headers.Add("messageid", Guid.NewGuid().ToString());

            if (scope_header == "retrieveFinancialInstitutions")
            {
                client.Headers.Add("IP", ip);
                client.Headers.Add("message-Id", Guid.NewGuid().ToString());
                client.Headers.Add("channel", this._bankColombiaHeadersRequestSettings.Channel);
            }

            //Console.WriteLine($"WARNING: Metodo: {scope_header}");
            //foreach (string headerKey in client.Headers.AllKeys)
            //{
            //    Console.WriteLine($"{headerKey}: {client.Headers[headerKey]}");
            //}

            return client;
        }

        #endregion


        #region POST

        public async Task<T> PostBankColombiaApiResponse<T>(string url, string access_token, string json_content, string scope_header = "", string ip = "", string firmwareMobile = "", string documentNumber = "",
                                                                                                                                                                                        string operatingSystem = "",
                                                                                                                                                                                        string deviceModel = "",
                                                                                                                                                                                        string osVersion = "",
                                                                                                                                                                                        string operator1 = "") where T : CommonPropertyResponseDto
        {
            var responseModel = default(T);
            var strResponse = string.Empty;
            using (var client = new HttpClient())
            {
                SetPostCommonHeaders(client, access_token, scope_header, ip, firmwareMobile, operatingSystem, deviceModel, osVersion, operator1);
                var response = await client.PostAsync(url, new StringContent(json_content, Encoding.UTF8, this._bankColombiaHeadersRequestSettings.AcceptBankCo));

                if (response.IsSuccessStatusCode)
                {
                    strResponse = await response.Content.ReadAsStringAsync();
                    responseModel = JsonConvert.DeserializeObject<T>(strResponse);
                    responseModel.responseCode = (int)response.StatusCode;
                }
                else
                {
                    strResponse = await response.Content.ReadAsStringAsync();
                    responseModel = Activator.CreateInstance<T>();
                    responseModel = JsonConvert.DeserializeObject<T>(strResponse);
                    responseModel.responseCode = (int)response.StatusCode;
                    responseModel.httpMessage = strResponse;

                    var input = new
                    {
                        url = url,
                        access_token = access_token,
                        json_content = json_content,
                        scope_header = scope_header
                    };

                    responseModel.moreInformation = JsonConvert.SerializeObject(input);
                    await DeleteBankcoUserWallet(strResponse, documentNumber);
                }
            }

            return responseModel;
        }

        public async Task<T> PostBankColombiaApply<T>(string url, string access_token, string json_content, string scope_header = "", string ip = "", string firmwareMobile = "", string documentNumber = "") where T : CommonPropertyStrResponseDto
        {
            var responseModel = new BankCoStrResponseDto();

            var client = new HttpClient();
            using (client = new HttpClient())
            {

                client = SetPostCommonHeaders(client, access_token, scope_header, ip, firmwareMobile);

                var response = await client.PostAsync(url, new StringContent(json_content, Encoding.UTF8, this._bankColombiaHeadersRequestSettings.AcceptBankCo));

                if (response.IsSuccessStatusCode)
                {
                    responseModel.strResponse = await response.Content.ReadAsStringAsync();
                    responseModel.responseCode = (int)response.StatusCode;
                }
                else
                {
                    responseModel.strResponse = await response.Content.ReadAsStringAsync();
                    responseModel.responseCode = (int)response.StatusCode;
                    responseModel.httpMessage = responseModel.strResponse;

                    var input = new
                    {
                        url = url,
                        access_token = access_token,
                        json_content = json_content,
                        scope_header = scope_header
                    };

                    responseModel.moreInformation = JsonConvert.SerializeObject(input);
                    await DeleteBankcoUserWallet(responseModel.strResponse, documentNumber);
                }
            }

            return responseModel as T;
        }

        // estas cabeceras para metodo post menos -> PostBankColombiaApiResponseWithHeaders
        private HttpClient SetPostCommonHeaders(HttpClient client, string access_token, string scope_header = "", string ip = "", 
                                                                                                                  string firmwareMobile = "", 
                                                                                                                  string operatingSystem = "", 
                                                                                                                  string deviceModel = "",
                                                                                                                  string osVersion = "",
                                                                                                                  string operator1 = "")
        {
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access_token);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(this._bankColombiaHeadersRequestSettings.Accept));
            client.DefaultRequestHeaders.Add("Accept", this._bankColombiaHeadersRequestSettings.AcceptBankCo);
            client.DefaultRequestHeaders.Add("IP", ip);
            client.DefaultRequestHeaders.Add("deviceId", GenerateUuidV5(firmwareMobile).ToString());
            client.DefaultRequestHeaders.Add("messageId", Guid.NewGuid().ToString());

            if (scope_header == "securityCodeGenerateAndSend" || scope_header == "securityCodeValidate")
            {
                client.DefaultRequestHeaders.Remove("messageId");
                client.DefaultRequestHeaders.Add("messageid", Guid.NewGuid().ToString());
            }

            //CashOut GenerateCOde
            if (scope_header == "cashOutGenerateCode")
                client.DefaultRequestHeaders.Add("message-id", Guid.NewGuid().ToString());

            // Sincronizcion cliente->validar Customer
            if (scope_header == "validateCustomerSync")
                client.DefaultRequestHeaders.Add("scope", this._bankColombiaHeadersRequestSettings.ScopeCustomerViability);

            // WalletInformation->Retrieve balance              CashIn -> preparar transaccion       
            if (scope_header == "retrieveBalanceWallet" || scope_header == "ciPrepareTransaction")
                client.DefaultRequestHeaders.Add("strongAuthentication", this._bankColombiaHeadersRequestSettings.BoolStrongAuthentication);

            //  autenticacion cliente RSI          renovacion RST
            if (scope_header == "rsiAuthentication" || scope_header == "rsiRenew")
            {
                var jwtToApi = this._bankCoProviderToApiService.GenerateJwtToBankCoApi();
                var certificatePem = this._bankCoProviderToApiService.ReadFileCertificatePem();
                client.DefaultRequestHeaders.Add("device-id", GenerateUuidV5(firmwareMobile).ToString());
                client.DefaultRequestHeaders.Add("strong-Authentication", this._bankColombiaHeadersRequestSettings.BoolStrongAuthentication);
                client.DefaultRequestHeaders.Add("message-id", Guid.NewGuid().ToString());
                client.DefaultRequestHeaders.Add("json-web-token", jwtToApi);
                client.DefaultRequestHeaders.Add("X-Client-Certificate", certificatePem);
                client.DefaultRequestHeaders.Add("Client-Id", this._bankColombiaCredentialsSettings.Client_Id);
            }

            //WalletPayments->Transferencias entre cuentas         CashOut GenerateCOde
            if (scope_header == "transferBetweenAccounts" || scope_header == "cashOutGenerateCode" || scope_header == "accountsTransfersVoid")
            {
                var jwtToApi = this._bankCoProviderToApiService.GenerateJwtToBankCoApi();
                var certificatePem = this._bankCoProviderToApiService.ReadFileCertificatePem();

                client.DefaultRequestHeaders.Add("strongAuthentication", this._bankColombiaHeadersRequestSettings.BoolStrongAuthentication);
                client.DefaultRequestHeaders.Add("json-web-token", jwtToApi);
                client.DefaultRequestHeaders.Add("X-Client-Certificate", certificatePem);

                if (scope_header != "cashOutGenerateCode")
                    client.DefaultRequestHeaders.Add("Client-Id", this._bankColombiaCredentialsSettings.Client_Id);
            }

            if (scope_header.Contains("wsRegisterTerms") || scope_header.Contains("wsWalletListProduct") || scope_header.Contains("wsWalletEnrollmentRegister"))
                client.DefaultRequestHeaders.Add("sessiontoken", scope_header.Split(":")[1]);

            if (scope_header == "createProduct")
            {               
                client.DefaultRequestHeaders.Add("device-model", deviceModel);
                client.DefaultRequestHeaders.Add("device-operation-system", operatingSystem);
                client.DefaultRequestHeaders.Add("operator-sim", operator1);
                client.DefaultRequestHeaders.Add("version-operation-system", osVersion);
            }

            return client;
        }

        #endregion


        #region COMPLEMENT_METHOD


        private static string GenerarDireccionIP(string scope_header = "")
        {
            var direccionIP = string.Empty;

            Random random = new Random();
            int octeto1 = random.Next(10, 256);
            int octeto2 = random.Next(0, 256);
            int octeto3 = random.Next(0, 256);
            int octeto4 = random.Next(0, 256);

            direccionIP = $"{octeto1}.{octeto2}.{octeto3}.{octeto4}";

            return direccionIP;
        }

        private static string GenerarDeviceId()
        {
            Random random = new Random();
            int numero = random.Next(0x10000000, 0x7FFFFFFF);
            string hexadecimal = numero.ToString("X").PadLeft(9, '0');

            return hexadecimal;
        }

        private async Task DeleteBankcoUserWallet(string json_content, string documentNumber)
        {
            if (string.IsNullOrEmpty(json_content) || string.IsNullOrEmpty(documentNumber))
                return;

            var errorResponse = JsonConvert.DeserializeObject<BankCoErrorResponseDto>(json_content);
            if (errorResponse.errors == null || errorResponse.errors.Count == 0)
                return;

            var codeErrorBankco = errorResponse.errors[0].code;
            var descriptionErrorBankco = errorResponse.errors[0].detail;

            if (codeErrorBankco == SingleConstants.Error_BP20280_ToDeleteRegister)
                await this._bankCoUserWalletRepository.DeleteUserBankcoWallet(documentNumber);

        }

        private Guid GenerateUuidV5(string name)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));
            var namespaceId = new Guid(_uuidSettings.NamespaceId);
            // Convert the namespace UUID to network order (big-endian)
            byte[] namespaceBytes = namespaceId.ToByteArray();
            SwapByteOrder(namespaceBytes);

            // Compute the hash of the namespace ID concatenated with the name
            byte[] nameBytes = Encoding.UTF8.GetBytes(name);
            byte[] hash;
            using (SHA1 sha1 = SHA1.Create())
            {
                sha1.TransformBlock(namespaceBytes, 0, namespaceBytes.Length, namespaceBytes, 0);
                sha1.TransformFinalBlock(nameBytes, 0, nameBytes.Length);
                hash = sha1.Hash;
            }

            // Create a new GUID from the first 16 bytes of the hash
            byte[] newGuid = new byte[16];
            Array.Copy(hash, 0, newGuid, 0, 16);

            // Set the four most significant bits (bits 12 through 15) of the
            // time_hi_and_version field to the appropriate 4-bit version number
            newGuid[6] = (byte)((newGuid[6] & 0x0F) | (5 << 4));

            // Set the two most significant bits (bits 6 and 7) of the
            // clock_seq_hi_and_reserved to zero and one, respectively
            newGuid[8] = (byte)((newGuid[8] & 0x3F) | 0x80);

            // Convert the resulting UUID to network order (big-endian)
            SwapByteOrder(newGuid);
            return new Guid(newGuid);
        }

        private static void SwapByteOrder(byte[] guid)
        {
            Swap(guid, 0, 3);
            Swap(guid, 1, 2);
            Swap(guid, 4, 5);
            Swap(guid, 6, 7);
        }

        private static void Swap(byte[] guid, int left, int right)
        {
            byte temp = guid[left];
            guid[left] = guid[right];
            guid[right] = temp;
        }

        #endregion


        #region CODE_COMMENT

        //public async Task<T> GetBankColombiaApiResponse<T>(string url, string access_token, string scope_header = "", string ip = "", string firmwareMobile = "") where T : CommonPropertyResponseDto
        //{
        //    var responseModel = default(T);
        //    var strResponse = string.Empty;
        //    using (var client = new HttpClient())
        //    {
        //        SetCommonHeaders(client, access_token, scope_header, ip, firmwareMobile);
        //        var response = await client.GetAsync(url);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            strResponse = await response.Content.ReadAsStringAsync();
        //            responseModel = JsonConvert.DeserializeObject<T>(strResponse);
        //            responseModel.responseCode = (int)response.StatusCode;
        //        }
        //        else
        //        {
        //            strResponse = await response.Content.ReadAsStringAsync();
        //            responseModel = Activator.CreateInstance<T>();
        //            responseModel = JsonConvert.DeserializeObject<T>(strResponse);
        //            responseModel.responseCode = (int)response.StatusCode;
        //            responseModel.httpMessage = strResponse;

        //            var input = new
        //            {
        //                url = url,
        //                access_token = access_token,
        //                scope_header = scope_header
        //            };

        //            responseModel.moreInformation = JsonConvert.SerializeObject(input);
        //        }
        //    }

        //    return responseModel;
        //}

        //public async Task<T> PostBankColombiaApiResponse<T>(string url, string access_token, string json_content, string scope_header = "", string ip = "", string firmwareMobile = "", string documentNumber = "") where T : CommonPropertyResponseDto
        //{
        //    this._logger.LogInformation($"Url: {url}");
        //    var responseModel = default(T);
        //    var strResponse = string.Empty;

        //    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        //    request = SetCommonPostHeaders(request, access_token, scope_header, ip, firmwareMobile);

        //    byte[] byteData = Encoding.UTF8.GetBytes(json_content);
        //    request.ContentLength = byteData.Length;

        //    try
        //    {
        //        using (Stream requestStream = request.GetRequestStream())
        //        {
        //            requestStream.Write(byteData, 0, byteData.Length);
        //        }

        //        using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
        //        {
        //            using (Stream responseStream = response.GetResponseStream())
        //            {
        //                using (StreamReader reader = new StreamReader(responseStream))
        //                {
        //                    strResponse = await reader.ReadToEndAsync();
        //                    responseModel = JsonConvert.DeserializeObject<T>(strResponse);
        //                    responseModel.responseCode = (int)response.StatusCode;
        //                }
        //            }
        //        }
        //    }
        //    catch (WebException ex)
        //    {
        //        if (ex.Response is HttpWebResponse errorResponse)
        //        {
        //            using (Stream errorResponseStream = errorResponse.GetResponseStream())
        //            {
        //                using (StreamReader reader = new StreamReader(errorResponseStream))
        //                {
        //                    strResponse = await reader.ReadToEndAsync();
        //                    responseModel = Activator.CreateInstance<T>();
        //                    responseModel = JsonConvert.DeserializeObject<T>(strResponse);
        //                    responseModel.responseCode = (int)errorResponse.StatusCode;
        //                    responseModel.httpMessage = strResponse;

        //                    var input = new
        //                    {
        //                        url = url,
        //                        access_token = access_token,
        //                        scope_header = scope_header
        //                    };

        //                    responseModel.moreInformation = JsonConvert.SerializeObject(input);
        //                    await DeleteBankcoUserWallet(strResponse, documentNumber);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            this._logger.LogError($"Excepción no controlada: {ex.Message}");
        //        }
        //    }

        //    return responseModel;
        //}

        //public async Task<T> PostBankColombiaApply<T>(string url, string access_token, string json_content, string scope_header = "", string ip = "", string firmwareMobile = "", string documentNumber = "") where T : CommonPropertyStrResponseDto
        //{
        //    this._logger.LogInformation($"Url: {url}");
        //    var responseModel = new BankCoStrResponseDto();
        //    var strResponse = string.Empty;

        //    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        //    request = SetCommonPostHeaders(request, access_token, scope_header, ip, firmwareMobile);

        //    byte[] byteData = Encoding.UTF8.GetBytes(json_content);
        //    request.ContentLength = byteData.Length;

        //    using (Stream requestStream = request.GetRequestStream())
        //    {
        //        requestStream.Write(byteData, 0, byteData.Length);
        //    }

        //    try
        //    {
        //        using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
        //        {
        //            using (Stream responseStream = response.GetResponseStream())
        //            {
        //                using (StreamReader reader = new StreamReader(responseStream))
        //                {
        //                    responseModel.strResponse = await reader.ReadToEndAsync();
        //                    responseModel.responseCode = (int)response.StatusCode;
        //                    responseModel.httpMessage = responseModel.strResponse;
        //                }
        //            }
        //        }
        //    }
        //    catch (WebException ex)
        //    {
        //        if (ex.Response is HttpWebResponse errorResponse)
        //        {
        //            using (Stream responseStream = errorResponse.GetResponseStream())
        //            {
        //                using (StreamReader reader = new StreamReader(responseStream))
        //                {
        //                    responseModel.strResponse = await reader.ReadToEndAsync();
        //                    responseModel.responseCode = (int)errorResponse.StatusCode;
        //                    responseModel.httpMessage = responseModel.strResponse;

        //                    var input = new
        //                    {
        //                        url = url,
        //                        access_token = access_token,
        //                        json_content = json_content,
        //                        scope_header = scope_header
        //                    };

        //                    responseModel.moreInformation = JsonConvert.SerializeObject(input);
        //                    await DeleteBankcoUserWallet(responseModel.strResponse, documentNumber);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            this._logger.LogError($"Excepción no controlada: {ex.Message}");
        //        }
        //    }

        //    return responseModel as T;
        //}

        //Estas cabeceras exclusivas para este metodo :  GetBankColombiaApiResponseWithHeaders  


        //private HttpWebRequest SetCommonPostHeaders(HttpWebRequest client, string access_token, string scope_header = "", string ip = "", string firmwareMobile = "")
        //{

        //    client.Method = "POST";
        //    client.ContentType = this._bankColombiaHeadersRequestSettings.Accept;
        //    client.Accept = this._bankColombiaHeadersRequestSettings.AcceptBankCo;
        //    client.Headers.Add("messageid", Guid.NewGuid().ToString());
        //    client.Headers.Add("IP", ip);
        //    //client.Headers.Add("deviceId", firmwareMobile.Replace("-", ""));
        //    var encodedFirmwareMobile = GenerateUuidV5(firmwareMobile.Replace("-", ""));
        //    client.Headers.Add("deviceId", encodedFirmwareMobile.ToString());
        //    client.Headers.Add("Authorization", "Bearer " + access_token);

        //    if (scope_header == "securityCodeGenerateAndSend" || scope_header == "securityCodeValidate")
        //    {
        //        client.Headers.Remove("messageId");
        //        client.Headers.Add("messageid", Guid.NewGuid().ToString());
        //    }

        //    //CashOut GenerateCOde
        //    if (scope_header == "cashOutGenerateCode" || scope_header == "rsiAuthentication" || scope_header == "rsiRenew")
        //        client.Headers.Add("message-id", Guid.NewGuid().ToString());

        //    // Sincronizcion cliente->validar Customer
        //    if (scope_header == "validateCustomerSync")
        //        client.Headers.Add("scope", this._bankColombiaHeadersRequestSettings.ScopeCustomerViability);

        //    // WalletInformation->Retrieve balance              CashIn -> preparar transaccion       
        //    if (scope_header == "retrieveBalanceWallet" || scope_header == "ciPrepareTransaction")
        //        client.Headers.Add("strongAuthentication", this._bankColombiaHeadersRequestSettings.BoolStrongAuthentication);

        //    //  autenticacion cliente RSI          renovacion RST
        //    if (scope_header == "rsiAuthentication" || scope_header == "rsiRenew")
        //    {
        //        var jwtToApi = this._bankCoProviderToApiService.GenerateJwtToBankCoApi();
        //        var certificatePem = this._bankCoProviderToApiService.ReadFileCertificatePem();

        //        client.Headers.Add("device-id", firmwareMobile.Replace("-", ""));
        //        client.Headers.Add("message-id", Guid.NewGuid().ToString());
        //        client.Headers.Add("strong-Authentication", this._bankColombiaHeadersRequestSettings.BoolStrongAuthentication);
        //        client.Headers.Add("json-web-token", jwtToApi);
        //        client.Headers.Add("X-Client-Certificate", certificatePem);
        //        //client.Headers.Add("Client-Id", this._bankColombiaCredentialsSettings.Client_Id);
        //        client.Headers.Remove("deviceId");
        //    }

        //    //WalletPayments->Transferencias entre cuentas         CashOut GenerateCOde
        //    if (scope_header == "transferBetweenAccounts" || scope_header == "cashOutGenerateCode" || scope_header == "accountsTransfersVoid")
        //    {
        //        var jwtToApi = this._bankCoProviderToApiService.GenerateJwtToBankCoApi();
        //        var certificatePem = this._bankCoProviderToApiService.ReadFileCertificatePem();

        //        client.Headers.Add("strongAuthentication", this._bankColombiaHeadersRequestSettings.BoolStrongAuthentication);
        //        client.Headers.Add("json-web-token", jwtToApi);
        //        client.Headers.Add("X-Client-Certificate", certificatePem);

        //        if (scope_header != "cashOutGenerateCode")
        //            client.Headers.Add("Client-Id", this._bankColombiaCredentialsSettings.Client_Id);
        //    }

        //    if (scope_header.Contains("wsRegisterTerms") || scope_header.Contains("wsWalletListProduct") || scope_header.Contains("wsWalletEnrollmentRegister"))
        //    {
        //        client.Headers.Add("sessiontoken", scope_header.Split(":")[1]);
        //    }

        //    if (scope_header == "createProduct")
        //    {
        //        client.Headers.Add("message-id", Guid.NewGuid().ToString());
        //        client.Headers.Add("device-model", "ANDROID");
        //        client.Headers.Add("device-operation-system", "IOS18");
        //        client.Headers.Add("operator-sim", "CLARO");
        //        client.Headers.Add("version-operation-system", "18.0.102.23");
        //    }

        //    return client;
        //}

        #endregion
    }
}
