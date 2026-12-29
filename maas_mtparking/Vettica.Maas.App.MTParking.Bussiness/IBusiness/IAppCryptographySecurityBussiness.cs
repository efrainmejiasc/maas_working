namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface IAppCryptographySecurityBussiness
    {
        string Decrypted(string strEncrypted);
        string Encrypted(string strToEncrypted);
    }
}
