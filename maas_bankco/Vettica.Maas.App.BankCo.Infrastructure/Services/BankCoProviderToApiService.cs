using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;


namespace Vettica.Maas.App.BankCo.Infrastructure.Services
{
    public class BankCoProviderToApiService : IBankCoProviderToApiService
    {
        private readonly BankColombiaCredentialsSettings _bankColombiaCredentialsSettings;
        private readonly BankColombiaTokenApiSettings _bankColombiaTokenApiSettings;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IAwsKmsService _awsKmsService;
        private readonly AwsKmsSettings _awsKmsSettings;
        public BankCoProviderToApiService(IOptions<BankColombiaTokenApiSettings> bankColombiaTokenApiSettings,
                                           IOptions<BankColombiaCredentialsSettings> bankColombiaCredentialsSettings,
                                          IWebHostEnvironment webHostEnvironment, IAwsKmsService awsKmsService, AwsKmsSettings awsKmsSettings)
        {
            this._bankColombiaCredentialsSettings = bankColombiaCredentialsSettings.Value;
            this._bankColombiaTokenApiSettings = bankColombiaTokenApiSettings.Value;
            this._webHostEnvironment = webHostEnvironment;
            this._awsKmsService = awsKmsService;
            this._awsKmsSettings = awsKmsSettings;
        }

        public string ReadFileCertificatePem()
        {

            return this._awsKmsSettings.PublicKeyFile;

        }

        public string ReadFileKeyPem()
        {
            var result = this._awsKmsSettings.PrivateKeyFile;
            result = result
                   .Replace("-----BEGIN PRIVATE KEY-----", "-----BEGIN PRIVATE KEY-----\r\n")
                   .Replace("-----END PRIVATE KEY-----", "\r\n-----END PRIVATE KEY-----");

            return result;

        }

        //ESTE ES PARA PRODUCCION
        public string GenerateJwtToBankCoApi()
        {
            var token = string.Empty;
            DateTimeOffset iat = DateTime.Now;
            DateTimeOffset exp = iat.AddSeconds(120);
            long min = 0x1000000000000; // Hexadecimal 1000000000000
            long max = 0xfffffffffff;   // Hexadecimal ffffffffffff
            Random random = new Random();
            long randomNonce = (long)(min + random.NextDouble() * (max - min + 1));
            string nonce = randomNonce.ToString("x");

            var expValue = exp.ToUnixTimeSeconds();
            var iatValue = iat.ToUnixTimeSeconds();

            var nonceGuid = Guid.NewGuid().ToString();

            using (var rsa = RSA.Create())
            {

                var jwtPayload = new JwtPayload
                {
                   { "iss", this._bankColombiaTokenApiSettings.Iss },
                   { "sum", this._bankColombiaCredentialsSettings.Client_Id },
                   { "aud", this._bankColombiaTokenApiSettings.Aud },
                   { "exp", expValue },
                   { "iat", iatValue },
                   { "nonce", nonceGuid}
                };

                string privateKeyPEM = ReadFileKeyPem();
                rsa.ImportFromPem(privateKeyPEM);
                var securityKey = new RsaSecurityKey(rsa);
                var credentials = new SigningCredentials(securityKey,
                SecurityAlgorithms.RsaSha256)
                {
                    CryptoProviderFactory = new CryptoProviderFactory { CacheSignatureProviders = false }
                };

                var jwtHeader = new JwtHeader(credentials);
                var jwtSecurityToken = new JwtSecurityToken(jwtHeader, jwtPayload);

                var tokenHandler = new JwtSecurityTokenHandler();
                token = tokenHandler.WriteToken(jwtSecurityToken);

                rsa.Dispose();
            };


            return token;
        }


        public async Task<string> GenerateUnsignedJwtToBankCoApiAsync()
        {
            var token = string.Empty;
            DateTime iat = DateTime.Now;
            DateTime exp = iat.AddSeconds(120);
            long min = 0x1000000000000; // Hexadecimal 1000000000000
            long max = 0xfffffffffff;   // Hexadecimal ffffffffffff
            Random random = new Random();
            long randomNonce = (long)(min + random.NextDouble() * (max - min + 1));
            string nonce = randomNonce.ToString("x");
            var expValue = (long)(exp - new DateTime(1970, 1, 1)).TotalSeconds;
            var iatValue = (long)(iat - new DateTime(1970, 1, 1)).TotalSeconds;
            var nonceGuid = Guid.NewGuid().ToString();

            var jwtPayload = new JwtPayload
            {
                { "iss", this._bankColombiaTokenApiSettings.Iss },
                { "sum", this._bankColombiaCredentialsSettings.Client_Id },
                { "aud", this._bankColombiaTokenApiSettings.Aud },
                { "exp", expValue },
                { "iat", iatValue },
                { "nonce", nonceGuid }
            };

            var jwtHeader = new JwtHeader();
            var jwtSecurityToken = new JwtSecurityToken(jwtHeader, jwtPayload);

            var tokenHandler = new JwtSecurityTokenHandler();
            token = tokenHandler.WriteToken(jwtSecurityToken);

            var tokenSigned = await this._awsKmsService.SignDataToApiBankCo(token);
            return tokenSigned;
        }


    }

}


