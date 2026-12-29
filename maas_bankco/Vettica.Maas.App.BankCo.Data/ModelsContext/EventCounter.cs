namespace Vettica.Maas.App.BankCo.Data.ModelsContext
{
    /// <summary>
    /// Tabla EventCounter 
    /// </summary>
    public class EventCounter
    {
        public int Id { get; set; }
        public Guid CognitoUserId { get; set; }
        public string EventName { get; set; }
        public int Counter { get; set; }
        public DateTime LastUpdateDate { get; set; }
    }
}
