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
    [Authorize(Policy = "CustomerPolicy")]
    public class RoutePlannerCustomerFavoritePlaceController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<RoutePlannerCustomerFavoritePlaceController> _logger;
        private readonly ICreateCustomerFavoritePlaceBusiness _createCustomerFavoritePlaceBusiness;
        private readonly IUpdateCustomerFavoritePlaceBusiness _updateCustomerFavoritePlaceBusiness;
        private readonly IDeleteCustomerFavoritePlaceBusiness _deleteCustomerFavoritePlaceBusiness;
        private readonly IRetrieveCustomerFavoritePlaceBusiness _retrieveCustomerFavoritePlaceBusiness;


        public RoutePlannerCustomerFavoritePlaceController(ILogger<RoutePlannerCustomerFavoritePlaceController> logger,
                                                           ICreateCustomerFavoritePlaceBusiness createCustomerFavoritePlaceBusiness,
                                                           IUpdateCustomerFavoritePlaceBusiness updateCustomerFavoritePlaceBusiness,
                                                           IDeleteCustomerFavoritePlaceBusiness deleteCustomerFavoritePlaceBusiness,
                                                           IRetrieveCustomerFavoritePlaceBusiness retrieveCustomerFavoritePlaceBusiness,
                                                           IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _createCustomerFavoritePlaceBusiness = createCustomerFavoritePlaceBusiness;
            _updateCustomerFavoritePlaceBusiness = updateCustomerFavoritePlaceBusiness;
            _deleteCustomerFavoritePlaceBusiness = deleteCustomerFavoritePlaceBusiness;
            _retrieveCustomerFavoritePlaceBusiness = retrieveCustomerFavoritePlaceBusiness;
        }


        /// <summary> 
        ///  Creacion de lugar favorito para  cliente 
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "CreateCustomerFavoritePlace")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(CommonPropertyResponseDto))]
        public async Task<ActionResult> CreateCustomerFavoritePlaceAsync([FromBody] CreateCustomerFavoritePlaceRequestDto model)
        {
            const string context = "RoutePlannerCustomerFavoritePlaceController/CreateCustomerFavoritePlaceAsync";
            if (!ModelState.IsValid)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 400, "El modelo no es valido"));

            try
            {
                var rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _createCustomerFavoritePlaceBusiness.CreateCustomerFavoritePlaceAsync(model,rpClientId);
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
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 500, ex.Message));
            }
        }

        /// <summary> 
        ///  Actualizar de lugar favorito para  cliente 
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "UpdateCustomerFavoritePlace")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(CommonPropertyResponseDto))]
        public async Task<ActionResult> UpdateCustomerFavoritePlaceAsync([FromBody] UpdateCustomerFavoritePlaceRequestDto model)
        {
            const string context = "RoutePlannerCustomerFavoritePlaceController/UpdateCustomerFavoritePlaceAsync";
            if (!ModelState.IsValid)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 400, "El modelo no es valido"));

            try
            {
                var rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _updateCustomerFavoritePlaceBusiness.UpdateCustomerFavoritePlaceAsync(model,rpClientId);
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
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 500, ex.Message));
            }
        }


        /// <summary> 
        ///  Elimina lugar favorito del  cliente 
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "DeleteCustomerFavoritePlace")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(CommonPropertyResponseDto))]
        public async Task<ActionResult> DeleteCustomerFavoritePlaceAsync([FromBody] DeleteCustomerFavoritePlaceRequestDto model)
        {
            const string context = "RoutePlannerCustomerFavoritePlaceController/DeleteCustomerFavoritePlaceAsync";
            if (!ModelState.IsValid)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 400, "El modelo no es valido"));

            try
            {
                var rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _deleteCustomerFavoritePlaceBusiness.DeleteCustomerFavoritePlaceAsync(model);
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
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 500, ex.Message));
            }
        }


        /// <summary>
        /// Retorna una lista de lugares favoritos.
        /// </summary>
        /// <param name="cognitoUserId">El identificador del usuario Cognito.</param>
        /// <returns>Una lista de lugares favoritos asociados al usuario.</returns>

        [HttpGet("{cognitoUserId}", Name = "RetrieveCustomerFavoritePlace")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RetrieveCustomerFavoritePlaceResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RetrieveCustomerFavoritePlaceResponseDto))]
        public async Task<ActionResult> RetrieveCustomerFavoritePlaceAsync(string cognitoUserId)
        {
            const string context = "RoutePlannerCustomerFavoritePlaceController/RetrieveCustomerFavoritePlaceAsync";
            if (string.IsNullOrEmpty(cognitoUserId ))
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RetrieveCustomerFavoritePlaceResponseDto(), false, 400, "El cognitoUserId no puede ser nulo o vacio"));

            try
            {
             var  rpClientId = Convert.ToInt32(HttpContext.Items["rpClientId"]);
                var response = await _retrieveCustomerFavoritePlaceBusiness.RetrieveCustomerFavoritePlaceAsync(cognitoUserId,rpClientId);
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
                _logger.ApiLog(500, context, "ERROR 005: Unhandled Exception", new { cognitoUserId = cognitoUserId }, ex);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RetrieveCustomerFavoritePlaceResponseDto(), false, 500, ex.Message));
            }
        }


    }
}
