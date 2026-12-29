namespace Vettica.Maas.App.BankCo.Constants.Enums
{
    public class DocumentEnum
    {
        public enum DocumentTypes 
        {
            CC = 0,

            CE = 1,

            FD = 2,

            IEPJ = 3,

            IEPN = 4,

            NIT = 5,

            PAS = 6,

            RC = 7,

            TI = 8
        }

        public static List<DocumentTypes> GetDocumentTypesList()
        {
            return Enum.GetValues(typeof(DocumentTypes)).Cast<DocumentTypes>().ToList();
        }

        public static string GetEnumNameFromValue(int value)
        {
            return Enum.GetName(typeof(DocumentTypes), value);
        }

        public static int GetEnumValueFromName(string name)
        {
            return (int)Enum.Parse(typeof(DocumentTypes), name);
        }
    }
}
