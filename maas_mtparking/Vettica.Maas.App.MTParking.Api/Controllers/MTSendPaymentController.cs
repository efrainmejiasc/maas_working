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
    public class MTSendPaymentController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly ILogger<MTSendPaymentController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IExecuteOnDemandQuotePaymentBusiness _executeOnDemandQuotePaymentBusiness;
        private readonly ICreateSendNotificationPaymentBusiness _createSendNotificationPaymentBusiness;

        public MTSendPaymentController(ILogger<MTSendPaymentController> logger,
                                       IHttpContextAccessor httpContextAccessor,
                                       IExecuteOnDemandQuotePaymentBusiness executeOnDemandQuotePaymentBusiness,
                                       ICreateSendNotificationPaymentBusiness createSendNotificationPaymentBusiness)
        {
            this._logger = logger;  
            this._httpContextAccessor = httpContextAccessor;
            this._executeOnDemandQuotePaymentBusiness = executeOnDemandQuotePaymentBusiness;
            this._createSendNotificationPaymentBusiness = createSendNotificationPaymentBusiness;
            this._controllerName = _httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }

        /// <summary> 
        /// Envia informacion de pago a aliados 
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "CreateOnDemandQuotePayment")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(SendNotificationPaymentOnDemandResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(SendNotificationPaymentOnDemandResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(SendNotificationPaymentOnDemandResponseDto))]
        public async Task<ActionResult> CreateOnDemandQuotePaymentAsync([FromBody] SendNotificationPaymentOnDemandRequestDto model)
        {
            try
            {
                var response = await this._createSendNotificationPaymentBusiness.CreateSendNotificationPaymentBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 001 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "CreateOnDemandQuotePaymentAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new SendNotificationPaymentOnDemandResponseDto(), false, 500, ex.Message));
            }
        }

        /// <summary> 
        /// Ejecuta pagos pendientes por peticion de un usuario contra el MS - PaymentsCard
        /// </summary>
        /// <returns></returns>
        [HttpPost(Name = "ExecuteOnDemandQuotePayment")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(PWExecuteOnDemandQuotePaymentCustomerResponseAppDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(PWExecuteOnDemandQuotePaymentCustomerResponseAppDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(PWExecuteOnDemandQuotePaymentCustomerResponseAppDto))]
        public async Task<ActionResult> ExecuteOnDemandQuotePaymentAsync([FromBody] PWExecuteOnDemandQuotePaymentCustomerRequestAppDto model)
        {
            try
            {
                var response = await this._executeOnDemandQuotePaymentBusiness.ExecuteOnDemandQuotePaymentAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 002 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "ExecuteOnDemandQuotePaymentAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new PWExecuteOnDemandQuotePaymentCustomerResponseAppDto(), false, 500, ex.Message));
            }
        }


     
    }
}
