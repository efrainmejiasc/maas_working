using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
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

    public class MTCustomerController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly ILogger<MTCustomerController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ICreateCustomerBusiness _createCustomerBusiness;
        private readonly IUpdateCustomerBusiness _updateCustomerBusiness;
        private readonly IDeleteCustomerBusiness _deleteCustomerBusiness;
        private readonly IRetrieveMTParkingCutomerRecordBusiness _retrieveMTParkingCutomerRecordBusiness;


        public MTCustomerController(ILogger<MTCustomerController> logger,
                                    IHttpContextAccessor httpContextAccessor,
                                    ICreateCustomerBusiness createCustomerBusiness,
                                    IUpdateCustomerBusiness updateCustomerBusiness,
                                    IDeleteCustomerBusiness deleteCustomerBusiness,
                                    IRetrieveMTParkingCutomerRecordBusiness retrieveMTParkingCutomerRecordBusiness)
        {
            this._logger = logger;
            this._httpContextAccessor = httpContextAccessor;
            this._createCustomerBusiness = createCustomerBusiness;
            this._updateCustomerBusiness = updateCustomerBusiness;
            this._deleteCustomerBusiness = deleteCustomerBusiness;
            this._retrieveMTParkingCutomerRecordBusiness = retrieveMTParkingCutomerRecordBusiness;
            this._controllerName = _httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }


        /// <summary>
        /// Crea Crea clientes en Mitte y permítales realizar acceso automático en sus ubicaciones. persistente en DB-VetticaMaas.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "CreateCustomer")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CreateCustomerResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CreateCustomerResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(CreateCustomerResponseDto))]
        public async Task<ActionResult> CreateCustomerAsync([FromBody] CreateCustomerRequestAppDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new CreateCustomerResponseDto(), false, 400, "El modelo no puede ser vacio"));

            try
            {
                var response = await this._createCustomerBusiness.CreateCustomerBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 001 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "CreateCustomerAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new CreateCustomerResponseDto(), false, 500, ex.Message));
            }
        }


        /// <summary>
        /// Agregue o elimina la relación entre el cliente y todas las ubicaciones asignadas a su canal
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "UpdateCustomer")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(UpdateCustomerResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(UpdateCustomerResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(UpdateCustomerResponseDto))]
        public async Task<ActionResult> UpdateCustomerAsync([FromBody] UpdateCustomerRequestAppDto model)
        {
            if (!ModelState.IsValid)
            return BadRequest(SetCommonPropertyResponse.SetClassResponse(new UpdateCustomerResponseDto(), false, 400, "El modelo no es valido"));

            try
            {
                var response = await this._updateCustomerBusiness.UpdateCustomerBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 002 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "UpdateCustomerAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new UpdateCustomerResponseDto(), false, 500, ex.Message));
            }
        }

        /// <summary>
        /// Elimina un cliente 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "DeleteCustomer")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(DeleteCustomerResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(DeleteCustomerResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(DeleteCustomerResponseDto))]
        public async Task<ActionResult> DeleteCustomerAsync([FromBody] DeleteCustomerRequestAppDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new DeleteCustomerResponseDto(), false, 400, "El modelo no puede ser vacio"));

            try
            {
                var response = await this._deleteCustomerBusiness.DeleteCustomerBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 003 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "DeleteCustomerAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new DeleteCustomerResponseDto(), false, 500, ex.Message));
            }
        }



        /// <summary>
        /// Devuelve listas de registros en MTParkinCustomer
        /// </summary>
        /// <param name="cognitoUserId"></param>
        /// <returns></returns>
        [HttpGet("{cognitoUserId}", Name = "RetrieveMTParkingCustomerRecord")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RetrieveMTParkingCustomerRecordAppResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RetrieveMTParkingCustomerRecordAppResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(RetrieveMTParkingCustomerRecordAppResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(RetrieveMTParkingCustomerRecordAppResponseDto))]
        public async Task<ActionResult> RetrieveMTParkingCustomerRecordAsync(string cognitoUserId)
        {
            if (string.IsNullOrEmpty(cognitoUserId))
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RetrieveMTParkingCustomerRecordAppResponseDto(), false, 400, "CognitoUserId  no puede ser vacio"));

            try
            {
                var response = await this._retrieveMTParkingCutomerRecordBusiness.RetrieveMTParkingCutomerRecordBusinessAsync(cognitoUserId);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return NotFound(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 004 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "RetrieveMTParkingCustomerRecordAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RetrieveMTParkingCustomerRecordAppResponseDto(), false, 500, ex.Message));
            }
        }

    }
}
