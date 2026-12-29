

using Vettica.Maas.App.RoutePlanner.Dtos.Application.SecurityDtos;

namespace Vettica.Maas.App.RoutePlanner.Api.SecurityToken
{
    public interface ITokenProvider
    {
        AccessTokenDto GenerarToken(bool externo, string scope,string allyName, int rpClientId);
    }
}
