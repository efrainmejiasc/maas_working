using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Common.Application;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response;

namespace Vettica.Maas.App.RoutePlanner.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Policy = "InformationPolicy")]
    public class RoutePlannerInformationController : ControllerBase
    {
        private readonly ILogger<RoutePlannerInformationController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHafasRetrieveDataInformationBusiness _hafasRetrieveDataInformationBusiness;
        private readonly IHafasRetrieveTimeTableInformationBusiness _hafasRetrieveTimeTableInformationBusiness;
        private readonly IHafasRetrieveDataInformationBearerBusiness _hafasRetrieveDataInformationBearerBusiness;


        public RoutePlannerInformationController(ILogger<RoutePlannerInformationController> logger,
                                                 IHttpContextAccessor httpContextAccessor,
                                                 IHafasRetrieveDataInformationBusiness hafasRetrieveDataInformationBusiness,
                                                 IHafasRetrieveTimeTableInformationBusiness hafasRetrieveTimeTableInformationBusiness,
                                                 IHafasRetrieveDataInformationBearerBusiness hafasRetrieveDataInformationBearerBusiness)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _hafasRetrieveDataInformationBusiness = hafasRetrieveDataInformationBusiness;
            _hafasRetrieveTimeTableInformationBusiness = hafasRetrieveTimeTableInformationBusiness;
            _hafasRetrieveDataInformationBearerBusiness = hafasRetrieveDataInformationBearerBusiness;
        }

        /// <summary> 
        /// Devuelve Gis Route
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveTimeTableInformation")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveTimeTableInformationResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveTimeTableInformationResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveTimeTableInformationResponseDto))]
        public async Task<ActionResult> RetrieveTimeTableInformationAsync()
        {
            const string context = "RoutePlannerInformationController/RetrieveTimeTableInformationAsync";
            try
            {
                var model = new RetrieveTimeTableInformationRequestDto ();
             var  rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveTimeTableInformationBusiness.HafasRetrieveTimeTableInformationAsync(model);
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
                _logger.ApiLog(500, context, "ERROR 001: Unhandled Exception", new { }, ex);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveTimeTableInformationResponseDto(), false, 500, ex.Message));
            }
        }


        /// <summary> 
        /// Devuelve Data Information 
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveDataInformation")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveDataInformationResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveDataInformationResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveDataInformationResponseDto))]
        public async Task<ActionResult> RetrieveDataInformationAsync()
        {
            const string context = "RoutePlannerInformationController/RetrieveDataInformationAsync";
            try
            {
                var model = new RetrieveDataInformationRequestDto();
             var  rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveDataInformationBusiness.HafasRetrieveDataInformationAsync(model);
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
                _logger.ApiLog(500, context, "ERROR 002: Unhandled Exception", new { }, ex);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveDataInformationResponseDto(), false, 500, ex.Message));
            }
        }


        /// <summary> 
        /// Devuelve Data Information Bearer
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveDataInformationBearer")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveDataInformationBearerResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveDataInformationBearerResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveDataInformationBearerResponseDto))]
        public async Task<ActionResult> RetrieveDataInformationBearerAsync()
        {
            const string context = "RoutePlannerInformationController/RetrieveDataInformationBearerAsync";
            try
            {
                RetrieveDataInformationBearerRequestDto model = new () ;
             var  rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveDataInformationBearerBusiness.HafasRetrieveDataInformationBearerAsync(model);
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
                _logger.ApiLog(500, context, "ERROR 003: Unhandled Exception", new { }, ex);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveDataInformationBearerResponseDto(), false, 500, ex.Message));
            }
        }

       

    }
}
