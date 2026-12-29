using Amazon.Runtime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson.IO;
using System.Net;
using System.Text.Json;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Common.Application;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response;

namespace Vettica.Maas.App.RoutePlanner.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Policy = "GisPolicy")]
    public class RoutePlannerGisController : ControllerBase
    {
        private readonly ILogger<RoutePlannerGisController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHafasRetrieveGisRouteBusiness _hafasRetrieveGisRouteBusiness;
        private readonly IHafasRetrieveJourneyPosBusiness _hafasRetrieveJourneyPosBusiness;
        private readonly IHafasRetrieveJourneyDetailBusiness _hafasRetrieveJourneyDetailBusiness;
        private readonly IHafasRetrieveLocationSearchHelperBusiness _hafasRetrieveLocationSearchHelperBusiness;
        private readonly IHafasRetrieveJourneyDetailRealTimeBusiness _hafasRetrieveJourneyDetailRealTimeBusiness;


        public RoutePlannerGisController(ILogger<RoutePlannerGisController> logger,
                                         IHttpContextAccessor httpContextAccessor,
                                         IHafasRetrieveGisRouteBusiness hafasRetrieveGisRouteBusiness,
                                         IHafasRetrieveJourneyPosBusiness hafasRetrieveJourneyPosBusiness,
                                         IHafasRetrieveJourneyDetailBusiness hafasRetrieveJourneyDetailBusiness,
                                         IHafasRetrieveLocationSearchHelperBusiness hafasRetrieveLocationSearchHelperBusiness,
                                         IHafasRetrieveJourneyDetailRealTimeBusiness hafasRetrieveJourneyDetailRealTimeBusiness)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _hafasRetrieveGisRouteBusiness = hafasRetrieveGisRouteBusiness;
            _hafasRetrieveJourneyPosBusiness = hafasRetrieveJourneyPosBusiness;
            _hafasRetrieveJourneyDetailBusiness = hafasRetrieveJourneyDetailBusiness;
            _hafasRetrieveLocationSearchHelperBusiness = hafasRetrieveLocationSearchHelperBusiness;
            _hafasRetrieveJourneyDetailRealTimeBusiness = hafasRetrieveJourneyDetailRealTimeBusiness;
        }

        /// <summary> 
        /// Devuelve Gis Route
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveGisRoute")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveGisRouteResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveGisRouteResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveGisRouteResponseDto))]
        public async Task<ActionResult> RetrieveGisRouteAsync([FromBody] RetrieveGisRouteRequestDto model)
        {
            const string context = "RoutePlannerGisController/RetrieveGisRouteAsync";
            try
            {
                var  rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveGisRouteBusiness.HafasRetrieveGisRouteAsync(model);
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
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveGisRouteResponseDto(), false, 500, ex.Message));
            }
        }



        /// <summary> 
        /// Devuelve Journey Detail
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveJourneyDetail")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveJourneyDetailResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveJourneyDetailResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveJourneyDetailResponseDto))]
        public async Task<ActionResult> RetrieveJourneyDetailAsync([FromBody] RetrieveJourneyDetailRequestDto model)
        {
            const string context = "RoutePlannerGisController/RetrieveJourneyDetailAsync";
            try
            {
                var rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveJourneyDetailBusiness.HafasRetrieveJourneyDetailAsync(model);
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
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveJourneyDetailResponseDto(), false, 500, ex.Message));
            }
        }

        /// <summary> 
        /// Devuelve Busqueda de Locaciones
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveLocationSearchHelper")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveLocationSearchHelperResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveLocationSearchHelperResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveLocationSearchHelperResponseDto))]
        public async Task<ActionResult> RetrieveLocationSearchHelperAsync([FromBody] RetrieveLocationSearchHelperRequestDto model)
        {
            const string context = "RoutePlannerGisController/RetrieveLocationSearchHelperAsync";
            try
            {
                var rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveLocationSearchHelperBusiness.HafasRetrieveLocationSearchHelperAsync(model);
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
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveLocationSearchHelperResponseDto(), false, 500, ex.Message));
            }
        }

        /// <summary> 
        /// Devuelve Journey Pos
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveJourneyPos")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveJourneyPosResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveJourneyPosResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveJourneyPosResponseDto))]
        public async Task<ActionResult> RetrieveJourneyPosAsync([FromBody] RetrieveJourneyPosRequestDto model)
        {
            const string context = "RoutePlannerGisController/RetrieveJourneyPosAsync";
            try
            {
                var rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveJourneyPosBusiness.HafasRetrieveJourneyPosAsync(model);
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
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveJourneyPosResponseDto(), false, 500, ex.Message));
            }
        }


        /// <summary> 
        /// Devuelve Journey Detail Real Time
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveJourneyDetailRealTime")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveJourneyDetailRealTimeResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveJourneyDetailRealTimeResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveJourneyDetailRealTimeResponseDto))]
        public async Task<ActionResult> RetrieveJourneyDetailRealTimeAsync([FromBody] RetrieveJourneyDetailRealTimeRequestDto model)
        {
            const string context = "RoutePlannerGisController/RetrieveJourneyDetailRealTimeAsync";
            try
            {
                var rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveJourneyDetailRealTimeBusiness.HafasRetrieveJourneyDetailRealTimeAsync(model);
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
                _logger.ApiLog(500, context, "ERROR 005: Unhandled Exception", model, ex);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveJourneyDetailRealTimeResponseDto(), false, 500, ex.Message));
            }
        }
    }
}
