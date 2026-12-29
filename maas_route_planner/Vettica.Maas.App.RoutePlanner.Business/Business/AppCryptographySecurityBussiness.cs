using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass;

namespace Vettica.Maas.App.RoutePlanner.Business.Business
{
    public class AppCryptographySecurityBussiness : IAppCryptographySecurityBussiness
    {
        private readonly AppCryptographySecuritySettings _appCryptographySecuritySettings;
        public AppCryptographySecurityBussiness(AppCryptographySecuritySettings appCryptographySecuritySettings)
        {
            this._appCryptographySecuritySettings = appCryptographySecuritySettings;
        }


        public string Encrypted(string strToEncrypted)
        {
            byte[] key = Convert.FromBase64String(this._appCryptographySecuritySettings.Key);
            byte[] vi = Convert.FromBase64String(this._appCryptographySecuritySettings.Vi);
            byte[] tag = Convert.FromBase64String(this._appCryptographySecuritySettings.Tag);

            using (var cipher = new AesGcm(key))
            {
                byte[] plaintextBytes = System.Text.Encoding.UTF8.GetBytes(strToEncrypted);
                byte[] ciphertext = new byte[plaintextBytes.Length];

                // Encrypt the data
                cipher.Encrypt(vi, plaintextBytes, ciphertext, tag);

                // Combine tag and ciphertext
                byte[] encryptedData = new byte[tag.Length + ciphertext.Length];
                Buffer.BlockCopy(tag, 0, encryptedData, 0, tag.Length);
                Buffer.BlockCopy(ciphertext, 0, encryptedData, tag.Length, ciphertext.Length);

                return Convert.ToBase64String(encryptedData);
            }
        }

        public string Decrypted(string strEncrypted)
        {
            byte[] encryptedData = Convert.FromBase64String(strEncrypted.Trim());
            byte[] key = Convert.FromBase64String(this._appCryptographySecuritySettings.Key);
            byte[] vi = Convert.FromBase64String(this._appCryptographySecuritySettings.Vi);
            byte[] tag = new byte[AesGcm.TagByteSizes.MaxSize]; // Initialize tag buffer

            // Split tag and ciphertext
            Buffer.BlockCopy(encryptedData, 0, tag, 0, tag.Length);
            int ciphertextStartIndex = tag.Length;
            int ciphertextLength = encryptedData.Length - ciphertextStartIndex;
            byte[] ciphertext = new byte[ciphertextLength];
            Buffer.BlockCopy(encryptedData, ciphertextStartIndex, ciphertext, 0, ciphertextLength);

            using (var cipher = new AesGcm(key))
            {
                // Decrypt the data
                byte[] plaintext = new byte[ciphertextLength]; // Length of ciphertext is length of plaintext
                cipher.Decrypt(vi, ciphertext, tag, plaintext);
                return System.Text.Encoding.UTF8.GetString(plaintext);
            }
        }

    }
}
