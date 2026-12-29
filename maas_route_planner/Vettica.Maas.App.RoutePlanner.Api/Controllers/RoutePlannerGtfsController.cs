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
    [Authorize(Policy = "GtfsPolicy")]
    public class RoutePlannerGtfsController : ControllerBase
    {
        private readonly ILogger<RoutePlannerGtfsController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IRetrieveAgencyRoutesGtfsBusiness _retrieveAgencyRoutesGtfsBusiness;
        private readonly IRetrieveStopsGtfsBusiness _retrieveStopsGtfsBusiness;

        public RoutePlannerGtfsController(ILogger<RoutePlannerGtfsController> logger,
                                          IHttpContextAccessor httpContextAccessor,
                                          IRetrieveStopsGtfsBusiness retrieveStopsGtfsBusiness,
                                          IRetrieveAgencyRoutesGtfsBusiness retrieveAgencyRoutesGtfsBusiness)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _retrieveAgencyRoutesGtfsBusiness = retrieveAgencyRoutesGtfsBusiness;
            _retrieveStopsGtfsBusiness = retrieveStopsGtfsBusiness;
        }

        /// <summary> 
        /// Devuelve lista de rutas segun agencias
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveAgencyRoutesGtfs")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RetrieveAgencyRoutesGtfsResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RetrieveAgencyRoutesGtfsResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(RetrieveAgencyRoutesGtfsResponseDto))]
        public async Task<ActionResult> RetrieveAgencyRoutesGtfsAsync([FromBody] RetrieveAgencyRoutesGtfsRequestDto model)
        {
            const string context = "RoutePlannerGtfsController/RetrieveAgencyRoutesGtfsAsync";
            try
            {
                var rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _retrieveAgencyRoutesGtfsBusiness.RetrieveAgencyRoutesAsync(model);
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
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RetrieveAgencyRoutesGtfsResponseDto(), false, 500, ex.Message));
            }
        }


        /// <summary> 
        /// Devuelve lista de paradas
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveStopsGtfs")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RetrieveStopsGtfsResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RetrieveStopsGtfsResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(RetrieveStopsGtfsResponseDto))]
        public async Task<ActionResult> RetrieveStopsGtfsAsync([FromBody] RetrieveStopsGtfsRequestDto model)
        {
            const string context = "RoutePlannerGtfsController/RetrieveStopsGtfsAsync";
            try
            {
                var rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _retrieveStopsGtfsBusiness.RetrieveStopsGtfsAsync(model);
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
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RetrieveStopsGtfsResponseDto(), false, 500, ex.Message));
            }
        }

    }
}
