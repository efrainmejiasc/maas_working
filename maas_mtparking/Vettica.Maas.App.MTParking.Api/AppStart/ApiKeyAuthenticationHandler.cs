using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;

namespace Vettica.Maas.App.MTParking.Api.AppStart
{
    public class ApiKeyAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly MaasAuthSettings _maasAuthSettings;

        public ApiKeyAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
                                           ILoggerFactory logger,
                                           UrlEncoder encoder,
                                           ISystemClock clock,
                                           MaasAuthSettings maasAuthSettings) : base(options, logger, encoder, clock)
        {
            this._maasAuthSettings = maasAuthSettings;
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var apiKeys = new List<string>
            {
                this._maasAuthSettings.ApiKeyTo_MITTE,
                this._maasAuthSettings.ApiKeyTo_ACCESSPARK,
                this._maasAuthSettings.ApiKeyTo_INCOMELEC
            };

            var endpoint = Context.GetEndpoint();
            if (endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null)
                return Task.FromResult(AuthenticateResult.NoResult());

            if (!Request.Headers.TryGetValue("api-key", out var extractedApiKey))
            {
                //("ERROR: APIKEY NO PROPORCIONADA");
                return Task.FromResult(AuthenticateResult.Fail("Api-Key is not provided."));
            }

            var apiKeyString = extractedApiKey.ToString();
            if (!apiKeys.Contains(apiKeyString))
            {
                //("ERROR: APIKEY NO VALIDA");
                return Task.FromResult(AuthenticateResult.Fail("Invalid Api-Key."));
            }

            var claims = new[] { new Claim(ClaimTypes.NameIdentifier, apiKeyString) };
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
