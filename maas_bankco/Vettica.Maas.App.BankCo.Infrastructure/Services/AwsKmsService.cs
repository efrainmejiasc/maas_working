using Amazon.KeyManagementService.Model;
using Amazon.KeyManagementService;
using System.Text;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Amazon;

namespace Vettica.Maas.App.BankCo.Infrastructure.Services
{
    public class AwsKmsService : IAwsKmsService
    {
        private readonly AwsKmsSettings _awsKmsSettings;
        public AwsKmsService(AwsKmsSettings awsKmsSettings) 
        {
            this._awsKmsSettings = awsKmsSettings;
        }


        public async Task<string> SignDataToApiBankCo(string plainText)
        {
            AmazonKeyManagementServiceClient? clientAWS = null;
            string? textSign = null;
            SignResponse? signResponse = null;


            string keyId = this._awsKmsSettings.Aws_Ksm_KeyId;
            byte[] data = Encoding.ASCII.GetBytes(plainText);

            MemoryStream memoryStream = new MemoryStream(data);
            Amazon.Runtime.AWSCredentials aWSCredentials = new Amazon.Runtime.BasicAWSCredentials(this._awsKmsSettings.Aws_Ksm_Access_Key, 
                                                                                                 this._awsKmsSettings.Aws_Ksm_Secret_Key);

            AmazonKeyManagementServiceConfig config = new AmazonKeyManagementServiceConfig()
            {
                AWSTokenProvider = new Amazon.Runtime.DefaultAWSTokenProviderChain(),
                AuthenticationServiceName = "kms",
                RegionEndpoint = RegionEndpoint.USEast1
            };

            clientAWS = new AmazonKeyManagementServiceClient(aWSCredentials, config);

            SignRequest signRequest = new SignRequest()
            {
                KeyId = keyId,
                Message = memoryStream,
                MessageType = MessageType.RAW,
                SigningAlgorithm = this._awsKmsSettings.Aws_Ksm_SigningAlgorithm
            };

             signResponse = await clientAWS.SignAsync(signRequest);

            textSign = Convert.ToBase64String(signResponse.Signature.ToArray());

            return textSign.Replace("=", "");

        }
    }
}
