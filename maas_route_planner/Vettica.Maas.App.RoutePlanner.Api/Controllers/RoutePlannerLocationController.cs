using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Common.Application;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Policy = "LocationPolicy")]
    public class RoutePlannerLocationController : ControllerBase
    {
        private readonly ILogger<RoutePlannerLocationController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHafasRetrieveLocationByNameBusiness _hafasRetrieveLocationByNameBusiness;
        private readonly IHafasRetrieveLocationSearchNearbyBusiness _hafasRetrieveLocationSearchNearbyBusiness;
        private readonly IHafasRetrieveLocationByProductFilterBusiness _hafasRetrieveLocationByProductFilterBusiness;
        private readonly IHafasRetrieveLocationSearchInBoundingBoxBusiness _hafasRetrieveLocationSearchInBoundingBoxBusiness;

        public  RoutePlannerLocationController(ILogger<RoutePlannerLocationController> logger,
                                               IHttpContextAccessor httpContextAccessor,
                                               IHafasRetrieveLocationByNameBusiness hafasRetrieveLocationByNameBusiness,
                                               IHafasRetrieveLocationSearchNearbyBusiness hafasRetrieveLocationSearchNearbyBusiness,
                                               IHafasRetrieveLocationByProductFilterBusiness hafasRetrieveLocationByProductFilterBusiness,
                                               IHafasRetrieveLocationSearchInBoundingBoxBusiness hafasRetrieveLocationSearchInBoundingBoxBusiness) 
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _hafasRetrieveLocationByNameBusiness = hafasRetrieveLocationByNameBusiness;
            _hafasRetrieveLocationSearchNearbyBusiness = hafasRetrieveLocationSearchNearbyBusiness;
            _hafasRetrieveLocationByProductFilterBusiness = hafasRetrieveLocationByProductFilterBusiness;
            _hafasRetrieveLocationSearchInBoundingBoxBusiness = hafasRetrieveLocationSearchInBoundingBoxBusiness;
        }

        /// <summary> 
        /// Devuelve una ubicacion por parametros relacionados a el nombre.
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveLocationByName")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(CommonPropertyResponseDto))]
        public async Task<ActionResult> RetrieveLocationByNameAsync([FromBody] RetrieveLocationByNameRequestDto model)
        {
            const string context = "RoutePlannerLocationController/RetrieveLocationByNameAsync";
            try
            {
             var  rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveLocationByNameBusiness.HafasRetrieveLocationByNameAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                {
                    _logger.ApiLog(response.httpCode, context, "Business Logic Error", response);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.ApiLog(500, context, "ERROR 001: Unhandled Exception", model, ex);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 500, ex.Message));
            }
        }


        /// <summary> 
        /// Devuelve una ubicacion por parametros relacionados a el producto.
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveLocationByProductFilter")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveLocationByProductFilterResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveLocationByProductFilterResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveLocationByProductFilterResponseDto))]
        public async Task<ActionResult> RetrieveLocationByProductFilterAsync([FromBody] RetrieveLocationByProductFilterRequestDto model)
        {
            const string context = "RoutePlannerLocationController/RetrieveLocationByProductFilterAsync";
            try
            {
             var  rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveLocationByProductFilterBusiness.HafasRetrieveLocationByProductFilterAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                {
                    _logger.ApiLog(response.httpCode, context, "Business Logic Error", response);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.ApiLog(500, context, "ERROR 002: Unhandled Exception", model, ex);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveLocationByProductFilterResponseDto(), false, 500, ex.Message));
            }
        }


        /// <summary> 
        /// Devuelve una ubicacion dentro de un cuadrante.
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveLocationSearchInBoundingBox")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveLocationSearchInBoundingBoxResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveLocationSearchInBoundingBoxResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveLocationSearchInBoundingBoxResponseDto))]
        public async Task<ActionResult> RetrieveLocationSearchInBoundingBoxAsync([FromBody] RetrieveLocationSearchInBoundingBoxRequestDto model)
        {
            const string context = "RoutePlannerLocationController/RetrieveLocationSearchInBoundingBoxAsync";
            try
            {
             var  rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveLocationSearchInBoundingBoxBusiness.HafasRetrieveLocationBySearchInBoundingBoxAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                {
                    _logger.ApiLog(response.httpCode, context, "Business Logic Error", response);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.ApiLog(500, context, "ERROR 003: Unhandled Exception", model, ex);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveLocationSearchInBoundingBoxResponseDto(), false, 500, ex.Message));
            }
        }



        /// <summary> 
        /// Devuelve una ubicacion por parametros relacionados a el nombre.
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveLocationSearchNearby")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveLocationSearchNearbyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveLocationSearchNearbyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveLocationSearchNearbyResponseDto))]
        public async Task<ActionResult> RetrieveLocationSearchNearbyAsync([FromBody] RetrieveLocationSearchNearbyRequestDto model)
        {
            const string context = "RoutePlannerLocationController/RetrieveLocationSearchNearbyAsync";
            try
            {
             var  rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveLocationSearchNearbyBusiness.HafasRetrieveLocationSearchNearbyAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                {
                    _logger.ApiLog(response.httpCode, context, "Business Logic Error", response);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.ApiLog(500, context, "ERROR 004: Unhandled Exception", model, ex);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveLocationSearchNearbyResponseDto(), false, 500, ex.Message));
            }
        }

    }
}
