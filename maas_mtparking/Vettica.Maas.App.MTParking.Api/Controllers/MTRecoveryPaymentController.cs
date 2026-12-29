using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Common.ObservabilityLogs;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MTRecoveryPaymentController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly ILogger<MTRecoveryPaymentController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUpdateTablesAfterPaymentRecoveryBussiness _updateTablesAfterPaymentRecoveryBussiness;

        public MTRecoveryPaymentController(ILogger<MTRecoveryPaymentController> logger,
                                           IHttpContextAccessor httpContextAccessor,
                                           IUpdateTablesAfterPaymentRecoveryBussiness updateTablesAfterPaymentRecoveryBussiness)
        {
            this._logger = logger;  
            this._httpContextAccessor = httpContextAccessor;
            this._updateTablesAfterPaymentRecoveryBussiness = updateTablesAfterPaymentRecoveryBussiness;
            this._controllerName = _httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }

        /// <summary>
        /// Actualiza tablas de parking tras recuperación de pagos diferidos
        /// </summary>
        /// <remarks>
        /// ## 📋 Descripción
        /// Procesa transacciones de pago para actualizar sesiones de parking:
        /// - Confirma pagos preautorizados/débitos directos
        /// - Maneja pagos parciales (monto menor/mayor)
        /// - Crea pagos diferidos para saldos restantes
        /// - Cancela pagos previos cuando corresponde
        ///
        /// ## 📝 Ejemplos de Request
        ///
        /// **Request 1 - Pago parcial (monto menor):**
        /// ```json
        /// {
        ///   "data": [{
        ///     "maasAppIdRequest": "2026011675315985",
        ///     "maasAppIdParentRequest": null,
        ///     "amountDebit": 8000,
        ///     "details": [{
        ///       "maasAppId": "2026011675315985",
        ///       "status": "CONFIRMED",
        ///       "order_uuid": "4CF6B9D9-B6B2-4B72-A1D1-46DBBA348525",
        ///       "deferredAmount":8000,
        ///       "deferredAmountDebit": 8000,
        ///       "pwResponseTransactionId": "4789",
        ///       "pwCustomerCardId": 123456
        ///     }, {
        ///       "maasAppId": "2026011625896357",
        ///       "status": "PENDING", 
        ///       "order_uuid": "4CF6B9D9-B6B2-9999-A1D1-46DBBA348525",
        ///       "deferredAmount": 2.00,
        ///       "deferredAmountDebit": 2.00,
        ///       "pwResponseTransactionId": "4790",
        ///       "pwCustomerCardId": 123456
        ///     }]
        ///   }]
        /// }
        /// ```
        ///
        /// **Request 2 - Pago completo (monto igual):**
        /// ```json
        /// {
        ///   "data": [{
        ///     "maasAppIdRequest": "2026011675395124",
        ///     "maasAppIdParentRequest": 2026011639745821,
        ///     "amountDebit": 1000,
        ///     "details": [{
        ///       "maasAppId": "2026011675395124",
        ///       "status": "CONFIRMED",
        ///       "order_uuid": "3336B9D9-B6B2-4B72-A1D1-46DBBA348525",
        ///       "deferredAmount": 1000,
        ///       "deferredAmountDebit": 1000,
        ///       "pwResponseTransactionId": "50478",
        ///       "pwCustomerCardId": 123456
        ///     }]
        ///   }]
        /// }
        /// ```
        ///
        /// ## 📦 Ejemplos de Response
        ///
        /// **Response 200 - Éxito (pago parcial):**
        /// ```json
        /// {
        ///   "httpCode": 200,
        ///   "statusRequest": true,
        ///   "moreInformation": "Proceso completado: Verificar los detalles.",
        ///   "data": [{
        ///     "maasAppId": "2026021578965412",
        ///     "maasAppIdParent": "",
        ///     "details": {
        ///       "sessionId": "2cca446a-fea8-44ac-831a-92367cd0c999",
        ///       "code": 200,
        ///       "message": "Actualizacion exitosa",
        ///       "paymentStatus": "CONFIRMED"
        ///     }
        ///   }]
        /// }
        /// ```
        ///
        /// **Response 400 - Transacción no válida:**
        /// ```json
        /// {
        ///   "httpCode": 400,
        ///   "statusRequest": true,
        ///   "moreInformation": "Proceso completado: Verificar los detalles.",
        ///   "data": [{
        ///     "maasAppId": "2026021578932145",
        ///     "maasAppIdParent": null,
        ///     "details": {
        ///       "sessionId": "",
        ///       "code": 400,
        ///       "message": "No se pudo determinar la transacción a actualizar.",
        ///       "paymentStatus": ""
        ///     }
        ///   }]
        /// }
        /// ```
        ///
        /// **Response 404 - Sesión no encontrada:**
        /// ```json
        /// {
        ///   "httpCode": 200,
        ///   "statusRequest": true,
        ///   "moreInformation": "Proceso completado: Verificar los detalles.",
        ///   "data": [{
        ///     "maasAppId": "2026021532568974",
        ///     "maasAppIdParent": null,
        ///     "details": {
        ///       "sessionId": "",
        ///       "code": 404,
        ///       "message": "No se encontró registro en MTParkingEndedSession",
        ///       "paymentStatus": ""
        ///     }
        ///   }]
        /// }
        /// ```
        ///
        /// ## ⚙️ Detalles Técnicos
        /// - **Método:** PUT
        /// - **Tablas actualizadas:**  MTParkingCreateSession,MTParkingEndedSession, MTParkingDeferredPayment
        /// - **Lógica de TransactionToUpdate:** Prioriza CONFIRMED, maneja CANCELED+CONFIRMED
        /// - **Códigos en `details.code`:** 
        ///   - `200` = Éxito
        ///   - `400` = Request inválido/Transacción no determinable
        ///   - `404` = Sesión/Registro no encontrado
        ///   - `422` = Sesión con datos inválidos 
        ///
        /// ## ⚠️ Validaciones
        /// - `maasAppIdRequest` requerido y no vacío
        /// - `amountDebit > 0`
        /// - `details` no puede estar vacío
        /// - Sesiones deben estar en estado PENDING
        /// - amountFinal > 0
        /// </remarks>
        [HttpPut(Name = "UpdateTablesAfterPaymentRecovery")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(UpdateTablesAfterPaymentRecoveryResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(UpdateTablesAfterPaymentRecoveryResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(UpdateTablesAfterPaymentRecoveryResponseDto))]
        public async Task<IActionResult> UpdateTablesAfterPaymentRecoveryAsync([FromBody] UpdateTablesAfterPaymentRecoveryRequestDto model)
        {
            if (model == null || model.data == null || !model.data.Any())
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new UpdateTablesAfterPaymentRecoveryResponseDto(), false, 400, "El modelo de entrada es incorrecto."));

            try
            {
                var response = await this._updateTablesAfterPaymentRecoveryBussiness.UpdateTablesAfterPaymentRecoveryAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 001 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "UpdateTablesAfterPaymentRecoveryAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new UpdateTablesAfterPaymentRecoveryResponseDto(), false, 500, ex.Message));
            }
        }
    }
}
