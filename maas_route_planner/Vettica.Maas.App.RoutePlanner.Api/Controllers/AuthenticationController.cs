using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Swashbuckle.AspNetCore.Annotations;
using Vettica.Maas.App.RoutePlanner.Api.SecurityToken;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Common.Application;
using Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass;
using Vettica.Maas.App.RoutePlanner.Dtos.Application.SecurityDtos;

namespace Vettica.Maas.App.RoutePlanner.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly ILogger<AuthenticationController> _logger;
        private readonly IAuthClientBusiness _authClientBusiness;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenProvider _tokenProvider;
        private readonly AppScopeClientSettings _appScopeClientSettings;
        public AuthenticationController(IAuthClientBusiness authClientBusiness,
                                        IHttpContextAccessor httpContextAccessor,
                                        ILogger<AuthenticationController> logger,
                                        ITokenProvider tokenProvider,
                                        AppScopeClientSettings appScopeClientSettings)
        {
            this._logger = logger;
            this._tokenProvider = tokenProvider;
            this._authClientBusiness = authClientBusiness;
            this._httpContextAccessor = httpContextAccessor;
            this._appScopeClientSettings = appScopeClientSettings;
            this._controllerName = this._httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }

        [AllowAnonymous]
        [HttpPost(Name = "RetrieveAccessToken")]
        [SwaggerOperation(Summary = "Retrieve Access Token", Description = "Retrieves an access token.")]
        [SwaggerResponse(StatusCodes.Status200OK, "The access token was successfully retrieved.", typeof(AccessTokenDto))]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "The 'scope' parameter is required.", typeof(string))]
        [SwaggerResponse(StatusCodes.Status404NotFound, "Failed to retrieve the access token.", typeof(string))]
        [SwaggerResponse(StatusCodes.Status500InternalServerError, "Error while retrieving the access token.", typeof(string))]
        public async Task<ActionResult> RetrieveAccessTokenAsync([FromForm] AuthenticationRequestDto request)
        {
            string authorizationHeaderValue = Request.Headers["Authorization"];

            if (!ModelState.IsValid)
                return BadRequest("Grant_Type y Scope son nesesarios");
            else if (string.IsNullOrEmpty(authorizationHeaderValue))
                return BadRequest("El encabezado de autorizacion no puede ser vacio");
            else if (request.Grant_Type.ToLower() != "grant_type" || (request.Scope != this._appScopeClientSettings.BoardPolicy && 
                                                                      request.Scope != this._appScopeClientSettings.CustomerPolicy &&
                                                                      request.Scope != this._appScopeClientSettings.GisPolicy &&
                                                                      request.Scope != this._appScopeClientSettings.InformationPolicy &&
                                                                      request.Scope != this._appScopeClientSettings.LocationPolicy &&
                                                                      request.Scope != this._appScopeClientSettings.TripPolicy &&
                                                                      request.Scope != this._appScopeClientSettings.GtfsPolicy))
                return BadRequest("Error en parametros del formulario");
            else if (authorizationHeaderValue.ToLower().Contains("Bearer"))
                return BadRequest("Para obtener el JWT, remueva la authorizacion Bearer");

            try
            {
                var clientBase64 = authorizationHeaderValue.Replace("Basic ", "");
                var strClient = Utilities.Base64Decode(clientBase64);
                var arrayClient = strClient.Split(':');
                if (arrayClient.Length < 2)
                    return BadRequest("El encabezado de autorizacion no Cumples con las normas de seguridad");

                var auth = await this._authClientBusiness.AuthAllyClientBusinessAsync(arrayClient[0], arrayClient[1]);
                if (auth != null)
                {
                    var objAccess = this._tokenProvider.GenerarToken(true, request.Scope, auth.Name,auth.RPClientId);
                    _logger.LogWarning("Auth 2.0 Success");
                    return Ok(objAccess);
                }
                else
                    return NotFound("No se pudo obtener el token de acceso.");
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/RetrieveAccessTokenAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return StatusCode(500, "Error al obtener el token de acceso.");
            }
        }

    }
}
