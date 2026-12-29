using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.Application;
using Vettica.Maas.App.PsePayments.Core.DTOs.Request;
using Vettica.Maas.App.PsePayments.Core.DTOs.Response;
using Vettica.Maas.App.PsePayments.Core.Interfaces;

namespace Vettica.Maas.App.PsePayments.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProcessPaymentTestController : ControllerBase
    {
        private readonly ILogger<ProcessPaymentTestController> _logger;
        private readonly string _controllerName;
        private readonly IPWProcessPaymentsBusiness _pWProcessPaymentsBusiness;

        public ProcessPaymentTestController(ILogger<ProcessPaymentTestController> logger,
                                                             IHttpContextAccessor httpContextAccessor,
                                                       IPWProcessPaymentsBusiness pWProcessPaymentsBusiness)
        {
            _logger = logger;
            _controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
            _pWProcessPaymentsBusiness = pWProcessPaymentsBusiness;
        }

        /// <summary>
        /// Función de controlador para testear tarea programada de procesar pagos de PSE que se ejecuara de manera programada.
        /// </summary>
        /// <remarks>
        /// </remarks>
        /// <returns></returns>
        [HttpPost(Name = "ProcessPaymentPse")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(ProcessPaymentsResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(ProcessPaymentsResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(ProcessPaymentsResponseDto))]
        public async Task<ActionResult> ProcessPaymentPseAsync()
        {
            try
            {
                var response = await _pWProcessPaymentsBusiness.ProcessPaymentsAsync();
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERROR 001 - Path: {Controller}/{Action}", nameof(ProcessPaymentTestController), nameof(ProcessPaymentPseAsync));

                // Devolvemos un error consistente con el contrato
                return StatusCode(StatusCodes.Status500InternalServerError, new ProcessPaymentsResponseDto
                {
                    httpCode = StatusCodes.Status500InternalServerError,
                    httpMessage = "Ocurrió un error inesperado al procesar pagos.",
                    statusRequest = false
                });
            }
        }
    }
}
