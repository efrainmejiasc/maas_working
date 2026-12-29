namespace Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices
{
    public interface IAwsKmsService
    {
        Task<string> EncryptedData(string plainText, string kmsKeyId);
        Task<string> DesencryptedData(string textoCifrado, string kmsTransportArnKeyId);

    }
}
