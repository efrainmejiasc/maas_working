using Amazon.KeyManagementService;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.Services;

namespace Vettica.Maas.App.PWPaymentsCard.Business.AwsBusiness
{
    public class AwsKmsBusiness : AwsKmsService, IAwsKmsBusiness
    {
        private readonly IKmsTransportKeysRepository _kmsTransportKeysRepository;
        public AwsKmsBusiness(IAmazonKeyManagementService amazonKeyManagementService,
                              IKmsTransportKeysRepository kmsTransportKeysRepository)
                              : base(amazonKeyManagementService)
        {
            this._kmsTransportKeysRepository = kmsTransportKeysRepository;
        }

        public async Task<T> DesencryptedDataFromJson<T>(string encryptedText, int idKey)
        {
            var kmsTransportKeys = await this._kmsTransportKeysRepository.GetKmsTransportKeys(idKey);
            if (kmsTransportKeys == null)
                throw new Exception("KmsTransportKeys no encontrada");

            var jsonDesncrypted = await this.DesencryptedData(encryptedText, kmsTransportKeys.Arn);
            var model = JsonConvert.DeserializeObject<T>(jsonDesncrypted);

            return model;
        }

        public async Task<string> EncryptedDataFromJson(string data, int idKey)
        {
            var kmsTransportKeys = await this._kmsTransportKeysRepository.GetKmsTransportKeys(idKey);
            if (kmsTransportKeys == null)
                throw new Exception("KmsTransportKeys no encontrada");

            var jsonEsncrypted = await this.EncryptedData(data, kmsTransportKeys.Arn);

            return jsonEsncrypted;
        }

        private string CleanBase64String(string base64String)
        {
            // Remueve cualquier caracter que no sea una letra, un dígito, un carácter de relleno o un símbolo de igual
            string cleanedString = Regex.Replace(base64String, @"[^a-zA-Z0-9\+/=]", "");
            // Remueve cualquier carácter de relleno extra al final de la cadena
            int paddingIndex = cleanedString.IndexOf('=');
            if (paddingIndex > 0)
            {
                cleanedString = cleanedString.Substring(0, paddingIndex);
            }
            return cleanedString;
        }
    }
}
