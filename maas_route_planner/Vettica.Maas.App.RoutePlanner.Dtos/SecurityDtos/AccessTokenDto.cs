using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.RoutePlanner.Dtos.Application.SecurityDtos
{
    public sealed class AccessTokenDto
    {
        public string Token { get; }
        public DateTime Expires { get; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="token">Cadena del token</param>
        /// <param name="expiresIn">Tiempo de expiracion</param>
        public AccessTokenDto(string token, int expiresIn, DateTime utcTime ,bool UsExterno = true)
        {
            Token = token;
            Expires = UsExterno ? utcTime.AddMinutes(expiresIn) : utcTime.AddDays(expiresIn);
        }
    }
}
