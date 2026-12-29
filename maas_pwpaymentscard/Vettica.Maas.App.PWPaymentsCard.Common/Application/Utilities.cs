using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Vettica.Maas.App.PWPaymentsCard.Common.Application
{
    public static class Utilities
    {
        public static decimal CalculatePorcent(decimal amount, int ratePorcent)
        {
            return (amount * ratePorcent) / 100;
        }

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
            return DateTime.Now;
        }

        public static bool ContainOnlyLetter(string cadena)
        {
            cadena = cadena.ToLower();
            cadena = cadena.Replace("ñ", "").Replace("á", "").Replace("é", "").Replace("í", "").Replace("ó", "").Replace("ú", "").Replace("ü", "");
            Regex regex = new Regex("[^a-zA-Z]");
            return regex.IsMatch(cadena);
        }

        public static bool ContainOnlyNumber(string cadena)
        {
            Regex regex = new Regex(@"\D");
            return regex.IsMatch(cadena);
        }

        public static bool NotIsEmailValid(string email)
        {
            string expresion = "\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*";
            bool resultado = false;
            if (Regex.IsMatch(email, expresion))
            {
                if (Regex.Replace(email, expresion, string.Empty).Length == 0)
                    resultado = true;
            }
            return resultado;
        }

        public static string ReturnStrDate(int n)
        {
            if (n >= 1 && n <= 9)
                return "0" + n.ToString();

            return n.ToString();
        }

        public static int CalculateDaysElapsed(DateTime currentDate, DateTime pastDate)
        {
            // Calcular la diferencia entre las fechas
            TimeSpan difference = currentDate - pastDate;

            // Devolver el número de días transcurridos
            return (int)difference.TotalDays;
        }


        public static string MaasAppIdGenerate(int numDigits)
        {
            string datePart = DateTime.Now.ToString("yyyyMMdd");
            byte[] randomBytes = new byte[8];
            RandomNumberGenerator.Fill(randomBytes);
            long randomNumber = BitConverter.ToInt64(randomBytes, 0);
            // Asegurar que esté en rango 100000000000 - 999999999999 (12 dígitos exactos)
            randomNumber = Math.Abs(randomNumber % 900000000000L) + 100000000000L;
            string randomPart = randomNumber.ToString();
            var transactionIdentifier = datePart + randomPart.Substring(0, numDigits);

            return transactionIdentifier;
        }

        private sealed class IpRange
        {
            public uint Start;  // dirección IPv4 como entero
            public uint End;
        }

        private static readonly IpRange[] BogotaRanges = new IpRange[]
        {
        // 190.147.112.0/22
        new IpRange { Start = IpToUint("190.147.112.0"), End = IpToUint("190.147.115.255") },
        // 190.147.28.0/22
        new IpRange { Start = IpToUint("190.147.28.0"), End = IpToUint("190.147.31.255") },
        // 190.145.32.0/24
        new IpRange { Start = IpToUint("190.145.32.0"), End = IpToUint("190.145.32.255") }
        };

        private static uint IpToUint(string ip)
        {
            var parts = ip.Split('.');
            if (parts.Length != 4) throw new ArgumentException("IP inválida");
            uint a = uint.Parse(parts[0]);
            uint b = uint.Parse(parts[1]);
            uint c = uint.Parse(parts[2]);
            uint d = uint.Parse(parts[3]);
            return (a << 24) | (b << 16) | (c << 8) | d;
        }

        private static string UintToIp(uint ipUint)
        {
            var a = (ipUint >> 24) & 0xFF;
            var b = (ipUint >> 16) & 0xFF;
            var c = (ipUint >> 8) & 0xFF;
            var d = ipUint & 0xFF;
            return $"{a}.{b}.{c}.{d}";
        }

        public static string RandomColombiaBogotaIPv4()
        {
            var rng = new Random();
            // elegir un rango al azar
            var range = BogotaRanges[rng.Next(BogotaRanges.Length)];

            // calcular rango de direcciones válidas dentro de ese bloque
            uint start = range.Start;
            uint end = range.End;

            // generar un número entre start y end
            uint offset = (uint)rng.Next((int)(end - start + 1));
            uint ipUint = start + offset;

            return UintToIp(ipUint);
        }

    }
}
