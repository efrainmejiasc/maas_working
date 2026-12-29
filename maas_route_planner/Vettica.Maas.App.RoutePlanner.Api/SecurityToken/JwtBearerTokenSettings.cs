namespace Vettica.Maas.App.RoutePlanner.Api.SecurityToken
{
    /// <summary>
    /// Configuracion para el JWT
    /// </summary>
    public class JwtBearerTokenSettings
    {
        public int Id { get; set; }
        public string NameIdentifier { get; set; }
        public string Email { get; set; }
        public string SecretKey { get; set; }
        public string PublicKey { get; set; }
        public string Audience { get; set; }
        public string Issuer { get; set; }
        public int ExpiryTimeInDays { get; set; }
        public int ExpiryTimeInMinutes { get; set; }

    }
}
