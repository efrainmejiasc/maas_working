using System.Text;

namespace Vettica.Maas.App.BankCo.Business.Helpers
{
    public static class StringMasker
    {
        public static string MaskString(this string original, int startIndex, int endIndex, char maskChar)
        {
            if (string.IsNullOrEmpty(original))
            {
                throw new ArgumentException("the string cannot be null or empty");
            }
            if (startIndex < 0 || endIndex >= original.Length || startIndex > endIndex)
            {
                // Manejo de errores si los índices son inválidos.
                throw new ArgumentException("Invalid indexes when masking");
            }

            StringBuilder maskedString = new StringBuilder(original);

            for (int i = startIndex; i <= endIndex; i++)
            {
                maskedString[i] = maskChar;
            }

            return maskedString.ToString();
        }
        public static string MaskString(this string original, int startIndex, int endIndex)
        {
            char maskChar = '*';
            if (string.IsNullOrEmpty(original))
            {
                throw new ArgumentException("the string cannot be null or empty");
            }
            if (startIndex < 0 || endIndex >= original.Length || startIndex > endIndex)
            {
                // Manejo de errores si los índices son inválidos.
                throw new ArgumentException("Invalid indexes when masking");
            }

            StringBuilder maskedString = new StringBuilder(original);

            for (int i = startIndex; i <= endIndex; i++)
            {
                maskedString[i] = maskChar;
            }

            return maskedString.ToString();
        }
    }
}
