using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Common.Application
{
    public class Utilities
    {
        public static string Base64Encode(string text)
        {
            var textBytes = System.Text.Encoding.UTF8.GetBytes(text);
            return System.Convert.ToBase64String(textBytes);
        }


        public static string Base64Decode(string base64)
        {
            var base64Bytes = System.Convert.FromBase64String(base64);
            return System.Text.Encoding.UTF8.GetString(base64Bytes);
        }


        public static string GenerarHashMd5(string input)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(input);
            using (MD5 md5 = MD5.Create())
            {
                byte[] hashBytes = md5.ComputeHash(bytes);
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                    sb.Append(hashBytes[i].ToString("x2"));
                return sb.ToString();
            }
        }

        public static DateTime TimeColombia()
        {
            //TimeZoneInfo bogotaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");
            //DateTime bogotaTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, bogotaTimeZone);
            //DateTime utcTime = bogotaTime.ToUniversalTime();

            //return utcTime;
            return DateTime.Now;
        }


        public static string GetPrivateKey(string cadena)
        {
            var privateKeyPem = cadena.Replace("\r\n", "");

            privateKeyPem = cadena.Replace("-----BEGIN PRIVATE KEY-----", "-----BEGIN PRIVATE KEY-----\r\n")
                                  .Replace("-----END PRIVATE KEY-----", "\r\n-----END PRIVATE KEY-----").Trim();
           
            return privateKeyPem;
        }

        public static string GetPublicKey(string cadena)
        {
            var publicKeyPem = cadena.Replace("\r\n", "");

            publicKeyPem = cadena.Replace("-----BEGIN CERTIFICATE-----", "-----BEGIN CERTIFICATE-----\r\n")
                                 .Replace("-----END CERTIFICATE-----", "\r\n-----END CERTIFICATE-----").Trim();
            
            return publicKeyPem;
        }

        public static int ConvertStringToIntOrDefault(string input)
        {
            if (int.TryParse(input, out int result))
            {
                return result;
            }
            return 0;
        }

    }
}
