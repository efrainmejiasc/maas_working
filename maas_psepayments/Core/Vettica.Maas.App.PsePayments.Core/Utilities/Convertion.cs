using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.Utilities
{
    public static class Convertion
    {
        public static string ToPascalCase(string text = "")
        {
            string result = text.ToLower().Split(new[] { " " }, StringSplitOptions.RemoveEmptyEntries).Select(s => char.ToUpperInvariant(s[0]) + s.Substring(1, s.Length - 1)).Aggregate(string.Empty, (s1, s2) => s1 + " " + s2);

            return result;
        }

        public static string ToEncryptPhoneNumber(string phoneNumber)
        {
            char[] x = phoneNumber.ToCharArray();
            for (int i = 0; i < 6; i++)
            {
                x[i] = '*';
            }
            string result = new string(x);
            return result;
        }

        public static string ChangeSpecialCharacters(string dataToChange)
        {
            string text = dataToChange.Normalize(NormalizationForm.FormD);
            Regex regex = new Regex("[^a-zA-Z0-9 ]");

            string textNoSpecialCharacters = regex.Replace(text, "");

            return textNoSpecialCharacters.Trim();
        }

        public static string ReturnStrDate(int n)
        {
            if (n >= 1 && n <= 9)
                return "0" + n.ToString();

            return n.ToString();
        }

        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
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
            TimeZoneInfo bogotaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");
            DateTime bogotaTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, bogotaTimeZone);
            DateTime utcTime = bogotaTime.ToUniversalTime();

            return utcTime;
        }
    }
}
