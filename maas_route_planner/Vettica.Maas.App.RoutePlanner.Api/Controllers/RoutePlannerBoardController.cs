using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.RoutePlanner.Business.Business;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Common.Application;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response;

namespace Vettica.Maas.App.RoutePlanner.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Policy = "BoardPolicy")]
    public class RoutePlannerBoardController : ControllerBase
    {
        private readonly ILogger<RoutePlannerBoardController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHafasRetrieveArrivalBoardBusiness _hafasRetrieveArrivalBoardBusiness;
        private readonly IHafasRetrieveDepartureBoardBusiness _hafasRetrieveDepartureBoardBusiness;
        public  RoutePlannerBoardController (ILogger<RoutePlannerBoardController> logger,
                                             IHttpContextAccessor httpContextAccessor,
                                             IHafasRetrieveArrivalBoardBusiness hafasRetrieveArrivalBoardBusiness,
                                             IHafasRetrieveDepartureBoardBusiness hafasRetrieveDepartureBoardBusiness)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _hafasRetrieveArrivalBoardBusiness = hafasRetrieveArrivalBoardBusiness;
            _hafasRetrieveDepartureBoardBusiness = hafasRetrieveDepartureBoardBusiness;
        }


        /// <summary> 
        /// Devuelve Tablero de Salida
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveDepartureBoard")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveDepartureBoardResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveDepartureBoardResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveDepartureBoardResponseDto))]
        public async Task<ActionResult> RetrieveDepartureBoardAsync([FromBody] RetrieveDepartureBoardRequestDto model)
        {
            const string context = "RoutePlannerBoardController/RetrieveDepartureBoardAsync";
            try
            {
             var  rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveDepartureBoardBusiness.HafasRetrieveDepartureBoardAsync(model);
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
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveDepartureBoardResponseDto(), false, 500, ex.Message));
            }
        }


        /// <summary> 
        /// Devuelve Tablero de Llegada
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveArrivalBoard")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveArrivalBoardResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveArrivalBoardResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveArrivalBoardResponseDto))]
        public async Task<ActionResult> RetrieveArrivalBoardAsync([FromBody] RetrieveArrivalBoardRequestDto model)
        {
            const string context = "RoutePlannerBoardController/RetrieveArrivalBoardAsync";
            try
            {
             var  rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveArrivalBoardBusiness.HafasRetrieveArrivalBoardAsync(model);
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
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveArrivalBoardResponseDto(), false, 500, ex.Message));
            }
        }
    }
}
