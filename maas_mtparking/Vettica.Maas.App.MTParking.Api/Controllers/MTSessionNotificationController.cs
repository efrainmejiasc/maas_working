using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Common.ObservabilityLogs;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;

namespace Vettica.Maas.App.MTParking.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "ApiKey")]
    public class MTSessionNotificationController : ControllerBase
    {

        private readonly string _controllerName;
        private readonly ILogger<MTSessionNotificationController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ISessionEndedNotificationBusiness _sessionEndedNotificationBusiness;
        private readonly ISessionCreatedNotificationBusiness _sessionCreatedNotificationBusiness;
        private readonly ISessionNotificationsRequestBusiness _sessionNotificationsRequestBusiness;
        private readonly ISessionInvoiceNotificationBusiness _sessionInvoiceNotificationBusiness;
        private readonly IRetrievePaymentCheckBusiness _retrievePaymentCheckBusiness;
        private readonly IRetrieveIdentifierCustomerBusiness _retrieveIdentifierCustomerBusiness;


        public MTSessionNotificationController(ILogger<MTSessionNotificationController> logger,
                                               IHttpContextAccessor httpContextAccessor,
                                               ICreateAutomaticAccessBusiness createAutomaticAccessBusiness,
                                               ISessionEndedNotificationBusiness sessionEndedNotificationBusiness,
                                               ISessionCreatedNotificationBusiness sessionCreatedNotificationBusiness,
                                               ISessionNotificationsRequestBusiness sessionNotificationsRequestBusiness,
                                               ISessionInvoiceNotificationBusiness sessionInvoiceNotificationBusiness,
                                               IRetrievePaymentCheckBusiness retrievePaymentCheckBusiness,
                                               IRetrieveIdentifierCustomerBusiness retrieveIdentifierCustomerBusiness)
        {
            this._logger = logger;
            this._httpContextAccessor = httpContextAccessor;
            this._sessionEndedNotificationBusiness = sessionEndedNotificationBusiness;
            this._sessionCreatedNotificationBusiness = sessionCreatedNotificationBusiness;
            this._sessionNotificationsRequestBusiness = sessionNotificationsRequestBusiness;
            this._sessionInvoiceNotificationBusiness = sessionInvoiceNotificationBusiness;
            this._retrievePaymentCheckBusiness = retrievePaymentCheckBusiness;
            this._retrieveIdentifierCustomerBusiness = retrieveIdentifierCustomerBusiness;
            this._controllerName = _httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }


        /// <summary>
        /// Notificación enviada cuando un vehículo identificado accede al lugar de estacionamiento.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Este endpoint recibe una notificación cuando un vehículo ingresa a una zona de estacionamiento.
        /// El sistema procesa la información de la sesión creada y registra el acceso del vehículo.
        /// </para>
        /// <para>
        /// Ejemplo de solicitud:
        /// <code>
        /// {
        ///   "sessionId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
        ///   "placeName": "La Floresta",
        ///   "placeId": "z9y8x7w6-v5u4-3210-ijkl-mn9876543210",
        ///   "actualStart": "2024-01-15T10:30:00Z", yyyy/MM/ddTHH:mm:ssZ
        ///   "credentialType": "LICENSE_PLATE", 
        ///   "localIdentifier": "ABC123",
        ///   "observerId": "camera-system-001",
        ///   "amount": "12500.34"
        /// }
        /// </code>
        /// </para>
        /// </remarks>
        /// <param name="model">Datos de la notificación de sesión creada</param>
        /// <returns>Resultado de la operación con el código de estado correspondiente</returns>
        /// <response code="200">Notificación procesada exitosamente</response>
        /// <response code="400">Solicitud mal formada o datos inválidos</response>
        /// <response code="422">Datos de entrada válidos pero no procesables</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost(Name = "sessionCreated")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(422)]
        [ProducesResponseType(500)]
        public async Task<ActionResult> SessionCreatedAsync([FromBody] SessionCreatedNotificationRequestDto model)
        {
            try
            {
                await this._sessionNotificationsRequestBusiness.SessionNotificationsRequestBusinessAsync("/api/MTSessionNotification/SessionCreated", JsonConvert.SerializeObject(model));

                if (!ModelState.IsValid)
                    return StatusCode(400, "Invalid Model");

                var response = await this._sessionCreatedNotificationBusiness.SessionCreatedNotificationBusinessAsync(model);
                if (response.httpCode == 200)
                    return Ok();
                else
                    return StatusCode(response.httpCode, response);
            }
            catch (Exception ex)
            {
                await this._sessionNotificationsRequestBusiness.SessionNotificationsRequestBusinessAsync("/api/MTSessionNotification/SessionCreated", $"StackTrace: {ex.StackTrace}");
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 001 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "SessionCreatedAsync", requestId);
                return StatusCode(500, $"INTERNAL SERVER ERROR: {ex.Message}");
            }
        }


        /// <summary>
        /// Notificación enviada cuando el vehículo sale del lugar de estacionamiento.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Este endpoint recibe una notificación cuando un vehículo finaliza su sesión de estacionamiento.
        /// El sistema procesa la información de la sesión finalizada, calcula los montos a pagar y actualiza el estado.
        /// </para>
        /// <para>
        /// Ejemplo de solicitud:
        /// <code>
        /// {
        ///   "sessionId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
        ///   "placeId": "z9y8x7w6-v5u4-3210-ijkl-mn9876543210",
        ///   "actualStart": "2024-01-15T10:30:00Z",
        ///   "actualEnd": "2024-01-15T12:45:00Z",
        ///   "credentialType": "LICENSE_PLATE",
        ///   "localIdentifier": "ABC123",
        ///   "currency": "COP",
        ///   "amountPaid": 0.00,
        ///   "amountDue": 300.00,
        ///   "taxIncluded": true,
        ///   "exitAssumed": true,
        ///   "paymentStatus": "PENDING",               PENDING, PAID
        ///   "observerId": "camera-system-001",
        ///   "quoteId": "qt-9876543210"
        /// }
        /// </code>
        /// </para>
        /// <para>
        /// <b>Nota:</b> Los timeouts (TaskCanceledException y TimeoutException) devuelven código 200 para 
        /// evitar reintentos automáticos del cliente, pero se registran internamente como errores.
        /// </para>
        /// </remarks>
        /// <param name="model">Datos de la notificación de sesión finalizada</param>
        /// <param name="cancellationToken">Token de cancelación para la operación asíncrona</param>
        /// <returns>Resultado de la operación con el código de estado correspondiente</returns>
        /// <response code="200">Notificación procesada exitosamente o timeout manejado</response>
        /// <response code="400">Solicitud mal formada o datos inválidos</response>
        /// <response code="404">Sesión no encontrada</response>
        /// <response code="422">Datos de entrada válidos pero no procesables</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost(Name = "sessionEnded")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(422)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> SessionEndedAsync([FromBody] SessionEndedNotificationRequestDto model, CancellationToken cancellationToken = default)
        {
            var logMessage = string.Empty;
            try
            {
                await this._sessionNotificationsRequestBusiness.SessionNotificationsRequestBusinessAsync("/api/MTSessionNotification/SessionEnded", JsonConvert.SerializeObject(model));

                if (!ModelState.IsValid)
                    return StatusCode(400, "Invalid Model");

                using var customCts = new CancellationTokenSource(TimeSpan.FromMinutes(4));
                using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, customCts.Token);

                var response = await this._sessionEndedNotificationBusiness.SessionEndedNotificationBusinessAsync(model);

                if (response.httpCode == 200)
                    return Ok();
                else
                    return StatusCode(response.httpCode, response);
            }
            catch (TaskCanceledException ex)
            {
                await this._sessionNotificationsRequestBusiness.SessionNotificationsRequestBusinessAsync("/api/MTSessionNotification/SessionEnded", $"Timeout Error: {ex.Message}");
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 002 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "SessionEndedAsync", requestId);
                return Ok(SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), true, 200, ex.Message)); // Devuelve 200 para timeout
            }
            catch (TimeoutException ex)
            {
                await this._sessionNotificationsRequestBusiness.SessionNotificationsRequestBusinessAsync("/api/MTSessionNotification/SessionEnded", $"Timeout Error: {ex.Message}");
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 002 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "SessionEndedAsync", requestId);
                return Ok(SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), true, 200, ex.Message)); // Devuelve 200 para timeout
            }
            catch (Exception ex)
            {
                await this._sessionNotificationsRequestBusiness.SessionNotificationsRequestBusinessAsync("/api/MTSessionNotification/SessionEnded", $"StackTrace: {ex.StackTrace}");
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 002 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "SessionEndedAsync", requestId);
                return StatusCode(500, $"INTERNAL SERVER ERROR: {ex.Message}");
            }
        }



        /// <summary>
        /// Notificación de factura electrónica a usuario.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Este endpoint recibe una notificación cuando se genera una factura electrónica 
        /// para una sesión de estacionamiento finalizada. El sistema envía la información 
        /// fiscal al usuario y registra los datos de la factura.
        /// </para>
        /// <para>
        /// Ejemplo de solicitud:
        /// <code>
        /// {
        ///   "assignedRightId": "9128734650072",
        ///   "sessionId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
        ///   "paymentId": "pay-9876543210",
        ///   "invoice": {
        ///     "invoiceSystem": "SAT_Digital",
        ///     "invoiceNumber": "FAC-2024-00012345",
        ///     "invoiceCode": "ABC123XYZ456DEF789",
        ///     "invoiceUrl": "https://sistema-fiscal.com/invoices/FAC-2024-00012345",
        ///     "invoiceId": "inv-001234567890",
        ///     "qrCode": "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAA..."
        ///   }
        /// }
        /// </code>
        /// </para>
        /// <para>
        /// <b>Nota:</b> La factura electrónica debe cumplir con los requisitos fiscales locales
        /// y ser generada por un sistema autorizado.
        /// </para>
        /// </remarks>
        /// <param name="model">Datos de la notificación de factura electrónica</param>
        /// <returns>Resultado de la operación con el código de estado correspondiente</returns>
        /// <response code="200">Factura notificada y procesada exitosamente</response>
        /// <response code="400">Solicitud mal formada o datos inválidos</response>
        /// <response code="404">Sesión o pago no encontrado</response>
        /// <response code="422">Datos de factura válidos pero no procesables</response>
        /// <response code="500">Error interno del servidor durante el procesamiento</response>
        [HttpPost(Name = "sessionInvoiceNotification")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(422)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> SessionInvoiceNotificationAsync([FromBody] SessionInvoiceNotificationRequestDto model)
        {
            try
            {
                await this._sessionNotificationsRequestBusiness.SessionNotificationsRequestBusinessAsync("/api/MTSessionNotification/SessionInvoiceNotification", JsonConvert.SerializeObject(model));

                if (!ModelState.IsValid)
                    return StatusCode(400, "Invalid Model");

                var response = await this._sessionInvoiceNotificationBusiness.SessionInvoiceNotificationBusinessAsync(model);
                if (response.httpCode == 200)
                    return Ok();
                else
                    return StatusCode(response.httpCode, response);
            }
            catch (Exception ex)
            {
                await this._sessionNotificationsRequestBusiness.SessionNotificationsRequestBusinessAsync("/api/MTSessionNotification/SessionInvoiceNotificationAsync", $"StackTrace: {ex.StackTrace}");
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 003 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "SessionInvoiceNotificationAsync", requestId);
                return StatusCode(500, $"INTERNAL SERVER ERROR: {ex.Message}");
            }
        }

        /// <summary> 
        /// Verifica pago con factura electronica
        /// </summary>
        /// <param name="assignedRightId"></param>
        /// <returns></returns>
        [HttpGet("{assignedRightId}", Name = "retrievePaymentCheck")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RetrievePaymentCheckResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RetrievePaymentCheckResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(RetrievePaymentCheckResponseDto))]
        public async Task<ActionResult> RetrievePaymentCheckAsync(string assignedRightId)
        {
            await this._sessionNotificationsRequestBusiness.SessionNotificationsRequestBusinessAsync("/api/MTSessionNotification/RetrievePaymentCheckAsync", "AssignedRightId: " + assignedRightId);

            if (string.IsNullOrEmpty(assignedRightId))
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RetrievePaymentCheckResponseDto(), false, 400, "El parametro assignedRightId es requerido."));

            try
            {
                var response = await this._retrievePaymentCheckBusiness.RetrievePaymentCheckBusinessAsync(assignedRightId);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                await this._sessionNotificationsRequestBusiness.SessionNotificationsRequestBusinessAsync("/api/MTSessionNotification/RetrievePaymentCheckAsync", $"StackTrace: {ex.StackTrace}");
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 004 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "RetrievePaymentCheckAsync", requestId);
                return StatusCode(500, $"INTERNAL SERVER ERROR: {ex.Message}");
            }
        }



        /// <summary>
        /// Informacion de usuarios Maas.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Este endpoint devuelve informacion de usuarios Maas
        /// asociada a  placa(s) de vehículo
        /// </para>
        /// <para>
        /// Ejemplo de solicitud:
        /// <code>
        /// GET /api/MTSessionNotification/RetrieveIdentifierCustomer/            Todos los registros 
        /// GET /api/MTSessionNotification/RetrieveIdentifierCustomer/0           Todos los registros
        /// GET /api/MTSessionNotification/RetrieveIdentifierCustomer/ABC123      Registro especifico
        /// </code>
        /// </para>
        /// <para>
        /// </para>
        /// <para>
        /// <b>Nota:</b> La placa debe ser proporcionada en el formato correspondiente  tres caracteres , tres digitos: DFG845
        /// 
        /// </para>
        /// </remarks>
        /// <param name="plate">Placa o matrícula del vehículo a consultar (opcional en la ruta)</param>
        /// <returns>Información del cliente </returns>
        /// <response code="200">Información recuperada exitosamente</response>
        /// <response code="400">Placa no proporcionada o formato inválido</response>
        /// <response code="404">No se encontró información para la placa proporcionada</response>
        /// <response code="500">Error interno del servidor durante la consulta</response>
        [HttpGet("{plate?}", Name = "RetrieveIdentifierCustomer")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RetrieveIdentifierCustomerResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RetrieveIdentifierCustomerResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(RetrieveIdentifierCustomerResponseDto))]
        public async Task<ActionResult> RetrieveIdentifierCustomerAsync([FromRoute] string plate = "")
        {
            await this._sessionNotificationsRequestBusiness.SessionNotificationsRequestBusinessAsync("/api/MTSessionNotification/RetrieveIdentifierCustomerAsync", "PLACA: " + plate);

            if (string.IsNullOrEmpty(plate))
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RetrieveIdentifierCustomerResponseDto(), false, 400, "El parametro assignedRightId es requerido."));
            try
            {
                var response = await this._retrieveIdentifierCustomerBusiness.RetrieveIdentifierCustomerBusinessAsync(plate);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                if (response.httpCode >= 404)
                    return NotFound(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                await this._sessionNotificationsRequestBusiness.SessionNotificationsRequestBusinessAsync("/api/MTSessionNotification/RetrieveIdentifierCustomerAsync", $"StackTrace: {ex.StackTrace}");
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 005 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "RetrieveIdentifierCustomerAsync", requestId);
                return StatusCode(500, $"INTERNAL SERVER ERROR: {ex.Message}");
            }
        }
    }
}
