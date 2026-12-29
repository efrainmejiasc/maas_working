using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Api.Controllers;
using System.IO;


namespace Vettica.Maas.App.RoutePlanner.Api.Attributes
{
    public class TokenMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<TokenMiddleware> _logger;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;

        public TokenMiddleware(RequestDelegate next, 
                              ILogger<TokenMiddleware> logger,
                              IAppCryptographySecurityBussiness appCryptographySecurityBussiness)
        {
            this._next = next;
            this._logger = logger;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
        }


        public async Task InvokeAsync(HttpContext context)
        {
            //Excluir metodos de controladors con []
            var path = context.Request.Path.Value;
            if (path.Contains("/RetrieveAccessToken", StringComparison.OrdinalIgnoreCase) ||
                path.Contains("/HealthCheck", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }
          

            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token))
            {
                //_logger.LogWarning("Token JWT no encontrado en el encabezado Authorization.");
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Token JWT no encontrado.");
                return;
            }

            var handler = new JwtSecurityTokenHandler();

            try
            {
                var jwtToken = handler.ReadJwtToken(token);
                var encriptRpClientId = jwtToken.Claims.FirstOrDefault(claim => claim.Type == "role")?.Value;

                if (!string.IsNullOrEmpty(encriptRpClientId))
                {
                    var rpClientId = this._appCryptographySecurityBussiness.Decrypted(encriptRpClientId);
                    if (string.IsNullOrEmpty(rpClientId))
                    {
                        //_logger.LogWarning("El claim 'role' no puede ser vacio");
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        await context.Response.WriteAsync("Token inválido.");
                        return;
                    }
                    context.Items["rpClientId"] = rpClientId.ToString();
                }
                else
                {
                    //_logger.LogWarning("El Access_Token generado incorrectamente Claim Role faltante en el token JWT.");
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("El Access_Token generado incorrectamente Claim Role faltante en el token JWT.");
                    return;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "El token JWT no está bien formado o es inválido.");
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Token JWT no válido.");
                return;
            }

            await _next(context);
        }

    }

}
