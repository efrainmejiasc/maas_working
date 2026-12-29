namespace Vettica.Maas.App.BankCo.Data.ModelsContext
{
    /// <summary>
    /// Tabla OtpConfirmations
    /// </summary>
    public class OtpConfirmation
    {
        public string Id { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string FirmwareMobile { get; set; }
        public bool Enable { get; set; }
    }
}
