using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Common.ObservabilityLogs;
using Vettica.Maas.App.MTParking.Dtos.Response;

namespace Vettica.Maas.App.MTParking.Api.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MTPlaceController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly ILogger<MTPlaceController> _logger;
        private readonly IGetPlaceBusiness _getPlaceBusiness;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IGetPlaceByIdBusiness _getPlaceByIdBusiness;


        public MTPlaceController(IGetPlaceBusiness getPlaceBusiness,
                                 ILogger<MTPlaceController> logger,
                                 IHttpContextAccessor httpContextAccessor,
                                 IGetPlaceByIdBusiness getPlaceByIdBusiness)
        {
            this._logger = logger;
            this._getPlaceBusiness = getPlaceBusiness;
            this._httpContextAccessor = httpContextAccessor;
            this._getPlaceByIdBusiness = getPlaceByIdBusiness;
            this._controllerName = _httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }

        /// <summary> 
        /// Devuelve Informacion de todos los parquiaderos asignados
        /// </summary>
        /// <returns></returns>
        [HttpGet(Name = "GetPlace")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RetrievePlaceResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RetrievePlaceResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(RetrievePlaceResponseDto))]
        public async Task<ActionResult> GetPlaceAsync()
        {
            try
            {
                var response = await this._getPlaceBusiness.GetPlaceBusinessAsync();
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 001 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "GetPlaceAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RetrievePlaceResponseDto(), false, 500, ex.Message));
            }
        }

        /// <summary> 
        /// Devuelve Informacion del parqueadero segun identificador
        /// </summary>
        /// <param name="placeId"></param>
        /// <returns></returns>
        [HttpGet("{placeId}", Name = "GetPlaceById")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RetrievePlaceResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RetrievePlaceResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(RetrievePlaceResponseDto))]
        public async Task<ActionResult> GetPlaceByIdAsync(string placeId)
        {
            if (string.IsNullOrEmpty(placeId))
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RetrievePlaceResponseDto(), false, 400, "El PlaceId no puede ser vacio"));

            try
            {
                var response = await this._getPlaceByIdBusiness.GetPlaceByIdBusinessAsync(placeId);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 002 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "GetPlaceByIdAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RetrievePlaceResponseDto(), false, 500, ex.Message));
            }
        }


    }
}

