using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Vettica.Maas.App.RoutePlanner.Business.Business;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Common.Application;
using Vettica.Maas.App.RoutePlanner.Dtos.Application.SecurityDtos;


namespace Vettica.Maas.App.RoutePlanner.Api.SecurityToken
{
    /// <summary>
    /// Clase del provedor de token
    /// </summary>
    public class TokenProvider : ITokenProvider
    {

        private readonly JwtBearerTokenSettings _jwtBearerTokenSettings;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;

        /// <summary>
        /// Contructor
        /// </summary>
        /// <param name="jwtBearerTokenSettings">Opciones de configuracion</param>
        /// <param name="appCryptographySecurityBussiness">Opciones de encriptacion</param>
        public TokenProvider(IOptions<JwtBearerTokenSettings> jwtBearerTokenSettings,
                             IAppCryptographySecurityBussiness appCryptographySecurityBussiness)
        {
            this._jwtBearerTokenSettings = jwtBearerTokenSettings.Value;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
        }

        /// <summary>
        /// General el token de autenticacion
        /// </summary>
        /// <param name="externo"></param>
        /// <param name="scope"></param>
        /// <param name="allyName"></param>
        /// <param name="rpClientId"></param>
        /// <returns></returns>
        public AccessTokenDto GenerarToken(bool externo, string scope, string allyName, int rpClientId)
        {
            DateTime utcTime = DateTime.Now;
            var tokenHandler = new JwtSecurityTokenHandler();
            var exp = 0;

            ClaimsIdentity claimsIdentity = new ClaimsIdentity(new Claim[]
            {
               new Claim(ClaimTypes.NameIdentifier, this._jwtBearerTokenSettings.NameIdentifier),
               new Claim(ClaimTypes.Name, allyName),
               new Claim(ClaimTypes.Role, this._appCryptographySecurityBussiness.Encrypted(rpClientId.ToString())),
               new Claim(ClaimTypes.Email, this._jwtBearerTokenSettings.Email),
               new Claim(ClaimTypes.DateOfBirth, utcTime.ToString()),
               new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
               new Claim("Scope", scope)
            });

            exp = (externo) ? _jwtBearerTokenSettings.ExpiryTimeInMinutes : _jwtBearerTokenSettings.ExpiryTimeInDays;

            // Obtener las claves desde las variables de entorno
            var privateKeyText = Utilities.GetPrivateKey(_jwtBearerTokenSettings.SecretKey);
            //Console.WriteLine(privateKeyText);
            var rsa = RSA.Create();
            rsa.ImportFromPem(privateKeyText.ToCharArray());

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = claimsIdentity,
                NotBefore = utcTime,
                Audience = _jwtBearerTokenSettings.Audience,
                Issuer = _jwtBearerTokenSettings.Issuer,
                Expires = (externo) ? utcTime.AddMinutes(_jwtBearerTokenSettings.ExpiryTimeInMinutes) : utcTime.AddDays(_jwtBearerTokenSettings.ExpiryTimeInDays),
                SigningCredentials = new SigningCredentials(new RsaSecurityKey(rsa), SecurityAlgorithms.RsaSha256)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return new AccessTokenDto(tokenString, exp, utcTime, externo);
        }




    }
}
