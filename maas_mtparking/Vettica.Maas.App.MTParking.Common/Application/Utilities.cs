using System.Security.Cryptography;
using System.Text;

namespace Vettica.Maas.App.MTParking.Common.Application
{
    public class Utilities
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
            //TimeZoneInfo bogotaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");
            //DateTime bogotaTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, bogotaTimeZone);
            //DateTime utcTime = bogotaTime.ToUniversalTime();

            return DateTime.Now;
        }

        public static string GetElapsedHoursAndMinutes(DateTime actualStart, DateTime actualEnd)
        {
            // Calcular la diferencia entre las dos fechas
            TimeSpan timeDifference = actualEnd - actualStart;

            // Obtener horas y minutos de la diferencia
            int hours = (int)timeDifference.TotalHours;
            int minutes = timeDifference.Minutes;

            // Formatear como "HH:mm"
            return $"{hours:D2}:{minutes:D2}";
        }

        public static int CalculateDaysElapsed(DateTime currentDate, DateTime pastDate)
        {
            // Calcular la diferencia entre las fechas
            TimeSpan difference = currentDate - pastDate;

            // Devolver el número de días transcurridos
            return (int)difference.TotalDays;
        }


        public static int CalculateMinutesElapsed(DateTime actualStart, DateTime actualEnd)
        {
            // Calculate the difference between the two dates
            TimeSpan difference = actualEnd - actualStart;

            // Return the total number of elapsed minutes
            return (int)difference.TotalMinutes;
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


        public static int GenerateDeferredAmount()
        {
            Random random = new Random();

            // Definimos el rango en múltiplos de 1000
            int min = 3000 / 1000;  // 
            int max = 7000 / 1000;  // 

            // Generamos un número aleatorio entre min y max (inclusive)
            int numeroAleatorio = random.Next(min, max + 1);

            // Multiplicamos por 1000 para obtener el número en el rango deseado
            return numeroAleatorio * 1000;
        }

        public static int CalcularComision(decimal monto,
                                           int intermediateAmount,
                                           int maxCommission,
                                           int minCommission,
                                           decimal ivaPorcentaje,
                                           decimal porcentOnDemandPayment)
        {
            decimal comisionBase;
            decimal comisionIva;
            decimal comisionTotal;

            if (monto < intermediateAmount)
                comisionBase = minCommission;
            else
                comisionBase = monto * porcentOnDemandPayment;
            

            comisionIva = comisionBase * ivaPorcentaje;
            comisionTotal = comisionBase + comisionIva;

            if (comisionTotal > maxCommission)
                comisionTotal = maxCommission;
            
            return Convert.ToInt32(Math.Ceiling(comisionTotal));
        }


        public static int CalcularComisionDesdeTotal(decimal total,
                                                     int intermediateAmount,
                                                     int maxCommission,
                                                     int minCommission,
                                                     decimal ivaPorcent,
                                                     decimal porcentFactorCommission,
                                                     decimal porcentOnDemandPayment)
        {
            if (total <= minCommission * (1 + ivaPorcent))
                return 0;


            if (total < intermediateAmount + (minCommission * ivaPorcent))
                return Convert.ToInt32(Math.Ceiling(minCommission * (1 + ivaPorcent)));

            else
            {
                decimal factorTotal = 1 + porcentOnDemandPayment * (1 + ivaPorcent);
                decimal montoOriginal = total / factorTotal;

                decimal comisionBase = montoOriginal * porcentOnDemandPayment;
                decimal comisionIva = comisionBase * ivaPorcent;

                decimal comisionTotal = comisionBase + comisionIva;

                if (comisionTotal > maxCommission)
                    comisionTotal = maxCommission;

                return Convert.ToInt32(Math.Ceiling(comisionTotal));
            }
        }

    }
}
