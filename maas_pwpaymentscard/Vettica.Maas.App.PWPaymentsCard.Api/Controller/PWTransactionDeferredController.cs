using Amazon.Runtime.Internal.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Common.ObservabilityLogs;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Api.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PWTransactionDeferredController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly ILogger<PWTransactionDeferredController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IPWSaveCardSecureBusiness _pwSaveCardSecureBusiness;
        private readonly IPWDeferredWorkFlowBusiness _pwDeferredWorkFlowBusiness;
        private readonly IPWCancelDeferredOrderBusiness _pwCancelDeferredOrderBusiness;
        private readonly IPWCreateDeferredOrderBusiness _pwCreateDeferredOrderBusiness;
        private readonly IPWConfirmDeferredOrderBusiness _pwConfirmDeferredOrderBusiness;
        private readonly IPWExecuteDeferredOrderBusiness _pwExecuteDeferredOrderBusiness;
        private readonly IPWDeferredWorkFlowPaymentBusiness _pwDeferredWorkFlowPaymentBusiness;


        public PWTransactionDeferredController(ILogger<PWTransactionDeferredController> logger,
                                               IHttpContextAccessor httpContextAccessor,
                                               IPWSaveCardSecureBusiness pwSaveCardSecureBusiness,
                                               IPWDeferredWorkFlowBusiness pwDeferredWorkFlowBusiness,
                                               IPWCancelDeferredOrderBusiness pwCancelDeferredOrderBusiness,
                                               IPWCreateDeferredOrderBusiness pwCreateDeferredOrderBusiness,
                                               IPWConfirmDeferredOrderBusiness pwConfirmDeferredOrderBusiness,
                                               IPWExecuteDeferredOrderBusiness pwExecuteDeferredOrderBusiness,
                                               IPWDeferredWorkFlowPaymentBusiness pwDeferredWorkFlowPaymentBusiness)
        {
            this._logger = logger;
            this._httpContextAccessor = httpContextAccessor;
            this._pwSaveCardSecureBusiness = pwSaveCardSecureBusiness;
            this._pwDeferredWorkFlowBusiness = pwDeferredWorkFlowBusiness;
            this._pwCancelDeferredOrderBusiness = pwCancelDeferredOrderBusiness;
            this._pwCreateDeferredOrderBusiness = pwCreateDeferredOrderBusiness;
            this._pwConfirmDeferredOrderBusiness = pwConfirmDeferredOrderBusiness;
            this._pwExecuteDeferredOrderBusiness = pwExecuteDeferredOrderBusiness;
            this._pwDeferredWorkFlowPaymentBusiness = pwDeferredWorkFlowPaymentBusiness;
            this._controllerName = this._httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }



        /// <summary>
        /// Crear orden con saldo aplazado
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "CreateDeferredOrder")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(PWCreateDeferredOrderResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(PWCreateDeferredOrderResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(PWCreateDeferredOrderResponseDto))]
        public async Task<ActionResult> CreateDeferredOrderAsync([FromBody] CreateDeferredOrderRequestDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new PWCreateDeferredOrderResponseDto(), false, 400, "El modelo no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwCreateDeferredOrderBusiness.CreateDeferredOrderBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 001 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "CreateDeferredOrderAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new PWCreateDeferredOrderResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }

        /// <summary>
        /// Ejecutar orden con saldo aplazado
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "ExecuteDeferredOrder")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(CommonPropertyResponseDto))]
        public async Task<ActionResult> ExecuteDeferredOrderAsync([FromBody] ExecuteOrderTcClientRequestDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 400, "El modelo no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwExecuteDeferredOrderBusiness.ExecuteDeferredOrderBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 002 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "ExecuteDeferredOrderAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }


        /// <summary>
        /// Confirmar orden con saldo aplazado
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "ConfirmDeferredOrder")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(CommonPropertyResponseDto))]
        public async Task<ActionResult> ConfirmDeferredOrderAsync([FromBody] ConfirmDeferredOrderRequestDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 400, "El modelo no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwConfirmDeferredOrderBusiness.ConfirmDeferredOrderBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 003 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "ConfirmDeferredOrderAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }

        /// <summary>
        /// Cancelar orden con saldo aplazado
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "CancelDeferredOrder")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(CommonPropertyResponseDto))]
        public async Task<ActionResult> CancelDeferredOrderAsync([FromBody] CancelDeferredOrderRequestDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 400, "El modelo no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwCancelDeferredOrderBusiness.CancelDeferredOrderBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 004 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "CancelDeferredOrderAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }

        /// <summary>
        /// Guardar tarjeta segura
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "SaveCardSecure")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(CommonPropertyResponseDto))]
        public async Task<ActionResult> SaveCardSecureAsync([FromBody] SaveCardSecureRequestDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 400, "El modelo no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwSaveCardSecureBusiness.SaveCardSecureBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 005 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "SaveCardSecureAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }

        /// <summary>
        /// Ejecuta el flujo de creación para un pago diferido.
        /// Transacción - Orden - Ejecución
        /// </summary>
        /// <remarks>
        /// Ejemplo de request:
        ///
        ///     POST /CreateDeferredPayment
        ///     {
        ///        "cognitoUserId": "c5e9d722-09aa-4bb9-a153-d783a6cea6b9",
        ///        "pwCustomerCardId": 78912,
        ///        "ip": "192.168.1.100",
        ///        "amount": "250000",
        ///        "additionalData": "Descripcion breve de la transaccion"
        ///     }
        ///
        /// </remarks>
        /// <param name="model">Datos de entrada para el proceso de pago diferido</param>
        /// <returns>Resultado del proceso de pago diferido con detalles de la transacción</returns>
        /// <response code="200">Flujo de pago diferido iniciado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos o incompletos</response>
        /// <response code="404">Datos no encotrados</response>
        /// <response code="422">Infraccion en regla de negocio</response>
        /// <response code="500">Error interno del servidor durante el procesamiento</response>
        [HttpPost(Name = "CreateDeferredPayment")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(DeferredWorkFlowResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(DeferredWorkFlowResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(DeferredWorkFlowResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.UnprocessableEntity, Type = typeof(DeferredWorkFlowResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(DeferredWorkFlowResponseDto))]
        public async Task<ActionResult> CreateDeferredPaymentAsync([FromBody] DeferredWorkFlowRequestDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new DeferredWorkFlowResponseDto(), false, 400, "El modelo no es valido", string.Empty));

            try
            {
                var response = await this._pwDeferredWorkFlowBusiness.PWDeferredWorkFlowBussinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else if (response.httpCode == 404)
                    return NotFound(response);
                else if (response.httpCode == 422)
                    return UnprocessableEntity(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 006 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "CreateDeferredPaymentAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new DeferredWorkFlowResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }



        /// <summary>
        /// Ejecuta un pago diferido previamente creado y autorizado.
        /// </summary>
        /// <remarks>
        /// Ejemplo de request:
        ///
        ///     POST /ExecuteDeferredPayment
        ///     {
        ///        "cognitoUserId": "c5e9d722-09aa-4bb9-a153-d783a6cea6b9",
        ///        "order_uuid": "ABAEF8D7-2565-4B81-8D2C-D56CB0E66DDE",
        ///        "reference": "3399",
        ///        "amountDebit": 250000,  
        ///        "confirm": true
        ///     }
        ///
        /// </remarks>
        /// <param name="model">Datos para la ejecución del pago diferido</param>
        /// <returns>Resultado de la ejecución del pago</returns>
        /// <response code="200">Pago ejecutado exitosamente</response>
        /// <response code="400">Datos inválidos o orden no encontrada</response>
        /// <response code="404">Datos no encotrados</response>
        /// <response code="422">Infraccion en regla de negocio</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost(Name = "ExecuteDeferredPayment")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(DeferredWorkFlowPaymentResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(DeferredWorkFlowPaymentResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(DeferredWorkFlowPaymentResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.UnprocessableEntity, Type = typeof(DeferredWorkFlowPaymentResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(DeferredWorkFlowPaymentResponseDto))]
        public async Task<ActionResult> ExecuteDeferredPaymentAsync([FromBody] DeferredWorkFlowPaymentRequestDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new DeferredWorkFlowPaymentResponseDto(), false, 400, "El modelo no es valido", string.Empty));

            try
            {
                var response = await this._pwDeferredWorkFlowPaymentBusiness.PWDeferredWorkFlowPaymentBussinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else if (response.httpCode == 404)
                    return NotFound(response);
                else if (response.httpCode == 422)
                    return UnprocessableEntity(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 007 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "ExecuteDeferredPaymentAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new DeferredWorkFlowPaymentResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }
    }
}