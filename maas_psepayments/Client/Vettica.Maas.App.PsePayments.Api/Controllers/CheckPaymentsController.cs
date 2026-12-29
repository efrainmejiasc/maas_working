using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.PsePayments.Core.DTOs.Response;
using Vettica.Maas.App.PsePayments.Core.Interfaces;

namespace Vettica.Maas.App.PsePayments.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CheckPaymentsController : ControllerBase
    {
        private readonly ILogger<CheckPaymentsController> _logger;
        private readonly string _controllerName;
        private readonly IPWGetPaymentStatusBusiness _pWGetPaymentStatusBusiness;

        public CheckPaymentsController(ILogger<CheckPaymentsController> logger,
                                                   IHttpContextAccessor httpContextAccessor,
                                            IPWGetPaymentStatusBusiness pWGetPaymentStatusBusiness)
        {
            _controllerName = _controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
            _logger = logger;
            _pWGetPaymentStatusBusiness = pWGetPaymentStatusBusiness;
        }

        /// <summary>
        /// Función de controlador para obtener el estado del pago de PSE.
        /// </summary>
        /// <remarks>
        /// </remarks>
        /// <returns>Se devuelve resultado del pago realizado anteriormente por PSE(EXITOSO, PENDIENTE O RECHAZADO).</returns>
        [HttpGet(Name = "GetPaymenStatus")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(GetPaymentStatusResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GetPaymentStatusResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(GetPaymentStatusResponseDto))]
        public async Task<ActionResult> GetPaymenStatusAsync(string paymentId)
        {
            try
            {
                var response = await _pWGetPaymentStatusBusiness.GetPaymentStatusAsync(paymentId);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);

                return StatusCode(response.httpCode, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERROR 001 - Path: {Controller}/{Action}", nameof(CheckPaymentsController), nameof(GetPaymenStatusAsync));

                // Devolvemos un error consistente con el contrato
                return StatusCode(StatusCodes.Status500InternalServerError, new GetPaymentStatusResponseDto
                {
                    httpCode = StatusCodes.Status500InternalServerError,
                    httpMessage = "Ocurrió un error inesperado al obtener el estado del pago.",
                    statusRequest = false
                });
            }
        }


    }
}
