namespace Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness
{
    public interface IAwsKmsBusiness
    {
        Task<string> EncryptedDataFromJson(string data, int idKey);
        Task<T> DesencryptedDataFromJson<T>(string encryptedText, int idKey);

    }
}
