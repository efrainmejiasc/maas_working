using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Reflection.Metadata;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Common.ObservabilityLogs;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Api.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MTAutomaticAccessController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly ILogger<MTAutomaticAccessController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ICreateAutomaticAccessBusiness _createAutomaticAccessBusiness;
        private readonly IDeleteAutomaticAccessBusiness _deleteAutomaticAccessBusiness;
        private readonly IRetrieveParkingCustomerActiveServiceBusiness _retrieveParkingCustomerActiveServiceBusiness;
        private readonly IRetrieveParkingCustomerServiceEndedLastBusiness _retrieveParkingCustomerServiceEndedLastBusiness;



        public MTAutomaticAccessController(ILogger<MTAutomaticAccessController> logger ,
                                           IHttpContextAccessor httpContextAccessor,
                                           ICreateAutomaticAccessBusiness createAutomaticAccessBusiness,
                                           IDeleteAutomaticAccessBusiness deleteAutomaticAccessBusiness,
                                           IRetrieveParkingCustomerActiveServiceBusiness retrieveParkingCustomerActiveServiceBusiness,
                                           IRetrieveParkingCustomerServiceEndedLastBusiness retrieveParkingCustomerServiceEndedLastBusiness)
        {
            this._logger = logger;
            this._httpContextAccessor = httpContextAccessor;
            this._createAutomaticAccessBusiness = createAutomaticAccessBusiness;
            this._deleteAutomaticAccessBusiness = deleteAutomaticAccessBusiness;
            this._retrieveParkingCustomerActiveServiceBusiness = retrieveParkingCustomerActiveServiceBusiness;
            this._retrieveParkingCustomerServiceEndedLastBusiness = retrieveParkingCustomerServiceEndedLastBusiness;
            this._controllerName = _httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }


        /// <summary>
        ///Otorga permiso al cliente para el acceso automático a una ubicación de estacionamiento. Sólo funciona si el cliente tiene acceso automaticAccess = false.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "CreateAutomaticAccess")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CreateAutomaticAccessResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CreateAutomaticAccessResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(CreateAutomaticAccessResponseDto))]
        public async Task<ActionResult> CreateAutomaticAccessAsync([FromBody] CreateAutomaticAccessRequestAppDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new CreateAutomaticAccessResponseDto(), false, 400, "El modelo no puede ser vacio"));

            try
            {
                var response = await this._createAutomaticAccessBusiness.CreateAutomaticAccessBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 001 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "CreateAutomaticAccessAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new CreateAutomaticAccessResponseDto(), false, 500, ex.Message));
            }
        }

        /// <summary>
        ///Otorga permiso al cliente para el acceso automático a una ubicación de estacionamiento. Sólo funciona si el cliente tiene acceso automaticAccess = false.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "DeleteAutomaticAccess")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(DeleteAutomaticAccessResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(DeleteAutomaticAccessResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(DeleteAutomaticAccessResponseDto))]
        public async Task<ActionResult> DeleteAutomaticAccessAsync([FromBody] DeleteAutomaticAccessRequestAppDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new DeleteAutomaticAccessResponseDto(), false, 400, "El modelo no puede ser vacio"));

            try
            {
                var response = await this._deleteAutomaticAccessBusiness.DeleteAutomaticAccessBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 002 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "DeleteAutomaticAccessAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new DeleteAutomaticAccessResponseDto(), false, 500, ex.Message));
            }
        }

        /// <summary>
        /// Devuelve listas de servicios activos de un usuario
        /// </summary>
        /// <param name="cognitoUserId"></param>
        /// <returns></returns>
        [HttpGet("{cognitoUserId}", Name = "RetrieveParkingCustomerActiveService")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RetrieveParkingCustomerActiveServiceAppResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RetrieveParkingCustomerActiveServiceAppResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(RetrieveParkingCustomerActiveServiceAppResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(RetrieveParkingCustomerActiveServiceAppResponseDto))]
        public async Task<ActionResult> RetrieveParkingCustomerActiveServiceAsync(string cognitoUserId)
        {
            if (string.IsNullOrEmpty(cognitoUserId))
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RetrieveParkingCustomerActiveServiceAppResponseDto(), false, 400, "CognitoUserId  no puede ser vacio"));

            try
            {
                var response = await this._retrieveParkingCustomerActiveServiceBusiness.RetrieveParkingCustomerActiveServiceBusinessAsync(cognitoUserId);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return NotFound(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 003 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "RetrieveParkingCustomerActiveServiceAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RetrieveParkingCustomerActiveServiceAppResponseDto(), false, 500, ex.Message));
            }
        }



        /// <summary>
        /// Devuelve listas de servicios para creacion de tickets
        /// </summary>
        /// <param name="cognitoUserId"></param>
        /// <returns></returns>
        [HttpGet("{cognitoUserId}", Name = "RetrieveParkingCustomerServiceEndedLast")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RetrieveParkingCustomerServiceEndedLastAppResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RetrieveParkingCustomerServiceEndedLastAppResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(RetrieveParkingCustomerServiceEndedLastAppResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(RetrieveParkingCustomerServiceEndedLastAppResponseDto))]
        public async Task<ActionResult> RetrieveParkingCustomerServiceEndedLastAsync(string cognitoUserId)
        {
            if (string.IsNullOrEmpty(cognitoUserId))
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RetrieveParkingCustomerServiceEndedLastAppResponseDto(), false, 400, "CognitoUserId  no puede ser vacio"));

            try
            {
                var response = await this._retrieveParkingCustomerServiceEndedLastBusiness.RetrieveParkingCustomerServiceEndedLastBusinessAsync(cognitoUserId);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return NotFound(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 004 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "RetrieveParkingCustomerServiceEndedLastAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RetrieveParkingCustomerServiceEndedLastAppResponseDto(), false, 500, ex.Message));
            }
        }
    }
}
