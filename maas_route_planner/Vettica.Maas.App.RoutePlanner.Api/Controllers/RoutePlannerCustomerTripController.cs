using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Common.Application;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Policy = "CustomerPolicy")]
    public class RoutePlannerCustomerTripController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<RoutePlannerCustomerTripController> _logger;
        private readonly IRetrieveCustomerTripBusiness _retrieveCustomerTripBusiness;

        public RoutePlannerCustomerTripController(ILogger<RoutePlannerCustomerTripController> logger,
                                                  IHttpContextAccessor httpContextAccessor,
                                                  IRetrieveCustomerTripBusiness retrieveCustomerTripBusiness)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _retrieveCustomerTripBusiness = retrieveCustomerTripBusiness;
        }


        /// <summary>
        /// Retorna una lista de tres ultimos viajes
        /// </summary>
        /// <param name="cognitoUserId">El identificador del usuario Cognito.</param>
        /// <returns> Retorna una lista de tres ultimos viajes</returns>

        [HttpGet("{cognitoUserId}", Name = "RetrieveCustomerTrip")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RetrieveCustomerTripResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RetrieveCustomerTripResponseDto))]
        public async Task<ActionResult> RetrieveCustomerTripAsync(string cognitoUserId)
        {
            const string context = "RoutePlannerCustomerTripController/RetrieveCustomerTripAsync";
            if (string.IsNullOrEmpty(cognitoUserId))
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RetrieveCustomerTripResponseDto(), false, 400, "El cognitoUserId no puede ser nulo o vacio"));

            try
            {
             var  rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _retrieveCustomerTripBusiness.RetrieveCustomerTripAsync(cognitoUserId, rpClientId);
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
                _logger.ApiLog(500, context, "ERROR 001: Unhandled Exception", new { cognitoUserId = cognitoUserId }, ex);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RetrieveCustomerTripResponseDto(), false, 500, ex.Message));
            }
        }
    }
}
