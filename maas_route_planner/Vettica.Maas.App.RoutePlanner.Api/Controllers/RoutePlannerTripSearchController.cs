using Microsoft.AspNetCore.Authorization;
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
    [Authorize(Policy = "TripPolicy")]
    public class RoutePlannerTripSearchController : ControllerBase
    {
        private readonly ILogger<RoutePlannerTripSearchController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHafasRetrieveTripSearchDoor2DoorBusiness _hafasRetrieveTripSearchDoor2DoorBusiness;
        private readonly IHafasRetrieveTripSearchStation2StationBusiness _hafasRetrieveTripSearchStation2StationBusiness;
        private readonly IHafasRetrieveTripSearchDoor2DoorIndividualBusiness _hafasRetrieveTripSearchDoor2DoorIndividualBusiness;

        public RoutePlannerTripSearchController(
            ILogger<RoutePlannerTripSearchController> logger,
            IHttpContextAccessor httpContextAccessor,
            IHafasRetrieveTripSearchDoor2DoorBusiness hafasRetrieveTripSearchDoor2DoorBusiness,
            IHafasRetrieveTripSearchStation2StationBusiness hafasRetrieveTripSearchStation2StationBusines,
            IHafasRetrieveTripSearchDoor2DoorIndividualBusiness hafasRetrieveTripSearchDoor2DoorIndividualBusiness)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _hafasRetrieveTripSearchDoor2DoorBusiness = hafasRetrieveTripSearchDoor2DoorBusiness;
            _hafasRetrieveTripSearchStation2StationBusiness = hafasRetrieveTripSearchStation2StationBusines;
            _hafasRetrieveTripSearchDoor2DoorIndividualBusiness = hafasRetrieveTripSearchDoor2DoorIndividualBusiness;
        }

        /// <summary> 
        /// Devuelve datos para viajes de puerta a puerta en ubicaciones
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveTripSearchDoor2Door")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveTripSearchDoor2DoorResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveTripSearchDoor2DoorResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveTripSearchDoor2DoorResponseDto))]
        public async Task<ActionResult> RetrieveTripSearchDoor2DoorAsync([FromBody] RetrieveTripSearchDoor2DoorRequestDto model)
        {
            const string context = "RoutePlannerTripSearchController/RetrieveTripSearchDoor2DoorAsync";
            try
            {
                var rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveTripSearchDoor2DoorBusiness.HafasRetrieveTripSearchDoor2DoorAsync(model, rpClientId);

                if (response.httpCode >= 200 && response.httpCode <= 299)
                {
                    return Ok(response);
                }
                else
                {
                    _logger.ApiLog(response.httpCode, context, "Business Logic Error", response);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                // Logueamos el error crítico con la excepción y el payload que lo causó
                _logger.ApiLog(500, context, "ERROR 001: Unhandled Exception", model, ex);

                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveTripSearchDoor2DoorResponseDto(), false, 500, ex.Message));
            }
        }


        /// <summary> 
        /// Devuelve datos para viajes de un solo individuo de puerta a puerta en ubicaciones
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveTripSearchDoor2DoorIndividual")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveTripSearchDoor2DoorIndividualResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveTripSearchDoor2DoorIndividualResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveTripSearchDoor2DoorIndividualResponseDto))]
        public async Task<ActionResult> RetrieveTripSearchDoor2DoorIndividualAsync([FromBody] RetrieveTripSearchDoor2DoorIndividualRequestDto model)
        {
            const string context = "RoutePlannerTripSearchController/RetrieveTripSearchDoor2DoorIndividualAsync";
            try
            {
                var rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveTripSearchDoor2DoorIndividualBusiness.HafasRetrieveTripSearchDoor2DoorIndividualAsync(model);

                if (response.httpCode >= 200 && response.httpCode <= 299)
                {
                    return Ok(response);
                }
                else
                {
                    _logger.ApiLog(response.httpCode, context, "Business Logic Error", response);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.ApiLog(500, context, "ERROR 002: Unhandled Exception", model, ex);

                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveTripSearchDoor2DoorIndividualResponseDto(), false, 500, ex.Message));
            }
        }


        /// <summary> 
        /// Devuelve datos para viajes de estacion a estacion
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "RetrieveTripSearchStation2Station")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(HafasRetrieveTripSearchStation2StationResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(HafasRetrieveTripSearchStation2StationResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(HafasRetrieveTripSearchStation2StationResponseDto))]
        public async Task<ActionResult> RetrieveTripSearchStation2StationAsync([FromBody] RetrieveTripSearchStation2StationRequestDto model)
        {
            const string context = "RoutePlannerTripSearchController/RetrieveTripSearchStation2StationAsync";
            try
            {
                var rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _hafasRetrieveTripSearchStation2StationBusiness.HafasRetrieveTripSearchStation2StationAsync(model);

                if (response.httpCode >= 200 && response.httpCode <= 299)
                {
                    return Ok(response);
                }
                else
                {
                    _logger.ApiLog(response.httpCode, context, "Business Logic Error", response);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.ApiLog(500, context, "ERROR 003: Unhandled Exception", model, ex);

                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new HafasRetrieveTripSearchStation2StationResponseDto(), false, 500, ex.Message));
            }
        }
    }
}