using Amazon.KeyManagementService;
using Amazon.KeyManagementService.Model;
using System.Security.Cryptography;
using System.Text;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Infrastructure.Services
{
    public class AwsKmsService : IAwsKmsService
    {
        private readonly IAmazonKeyManagementService _amazonKeyManagementService;
        public AwsKmsService(IAmazonKeyManagementService amazonKeyManagementService)
        {
            this._amazonKeyManagementService = amazonKeyManagementService;
        }

        public async Task<string> DesencryptedData(string textoCifrado, string kmsTransportArnKeyId)
        {
            byte[] encryptedBytes = Convert.FromBase64String(textoCifrado);

            var decryptRequest = new DecryptRequest
            {
                CiphertextBlob = new MemoryStream(encryptedBytes),
                KeyId = kmsTransportArnKeyId,
                EncryptionAlgorithm = EncryptionAlgorithmSpec.RSAES_OAEP_SHA_256
            };

            var decryptResponse = await _amazonKeyManagementService.DecryptAsync(decryptRequest);
            string decryptedText = Encoding.UTF8.GetString(decryptResponse.Plaintext.ToArray());
            return decryptedText;
        }

        public async Task<string> EncryptedData(string plainText, string kmsKeyId)
        {
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

            GenerateDataKeyResponse dataKeyResponse = await _amazonKeyManagementService.GenerateDataKeyAsync(new GenerateDataKeyRequest
            {
                KeyId = kmsKeyId,
                KeySpec = DataKeySpec.AES_256
            });

            using (Aes aes = Aes.Create())
            {
                aes.Key = dataKeyResponse.Plaintext.ToArray();
                aes.GenerateIV();

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    memoryStream.Write(aes.IV, 0, aes.IV.Length);

                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(plainBytes, 0, plainBytes.Length);
                        cryptoStream.FlushFinalBlock();
                    }

                    byte[] encryptedBytes = memoryStream.ToArray();

                    EncryptResponse encryptResponse = await _amazonKeyManagementService.EncryptAsync(new EncryptRequest
                    {
                        KeyId = kmsKeyId,
                        Plaintext = dataKeyResponse.Plaintext
                    });

                    byte[] encryptedData = new byte[encryptResponse.CiphertextBlob.Length + encryptedBytes.Length];
                    Buffer.BlockCopy(encryptResponse.CiphertextBlob.ToArray(), 0, encryptedData, 0, (int)encryptResponse.CiphertextBlob.Length);
                    Buffer.BlockCopy(encryptedBytes, 0, encryptedData, (int)encryptResponse.CiphertextBlob.Length, encryptedBytes.Length);

                    string encryptedText = Convert.ToBase64String(encryptedData);
                    return encryptedText;
                }
            }
        }
    }
}
