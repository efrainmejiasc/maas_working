namespace Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness
{
    public interface IAppCryptographySecurityBussiness
    {
        string Decrypted(string strEncrypted);
        string Encrypted(string strToEncrypted);
    }
}
