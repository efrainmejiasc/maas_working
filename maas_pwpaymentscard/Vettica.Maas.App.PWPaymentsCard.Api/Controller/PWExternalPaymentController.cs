using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Common.ObservabilityLogs;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Api.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PWExternalPaymentController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly ILogger<PWExternalPaymentController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IPWCardParkingOnDemandQuotePaymentBusiness _pwCardParkingOnDemandQuotePaymentBusiness;
        private readonly IPWPaymentBusiness _pwPayment;
        private readonly IRecoveryRequestClientBusiness _pwRecoveryRequestClientBusiness;
        private readonly IPWRetrieveDeferredTransactionPendingBusiness _pwRetrieveDeferredTransactionPendingBusiness;
        public PWExternalPaymentController(IPWPaymentBusiness pwPayment,
                                           ILogger<PWExternalPaymentController> logger,
                                           IHttpContextAccessor httpContextAccessor,
                                           IRecoveryRequestClientBusiness pwRecoveryRequestClientBusiness,
                                           IPWCardParkingOnDemandQuotePaymentBusiness pwCardParkingOnDemandQuotePaymentBusiness,
                                           IPWRetrieveDeferredTransactionPendingBusiness pwRetrieveDeferredTransactionPendingBusiness)
        {
            this._logger = logger;
            this._pwPayment = pwPayment;
            this._httpContextAccessor = httpContextAccessor;
            this._pwRecoveryRequestClientBusiness = pwRecoveryRequestClientBusiness;
            this._pwCardParkingOnDemandQuotePaymentBusiness = pwCardParkingOnDemandQuotePaymentBusiness;
            this._pwRetrieveDeferredTransactionPendingBusiness = pwRetrieveDeferredTransactionPendingBusiness;
            this._controllerName = _httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }

        /// <summary>
        /// Ejecuta pago de parquiadero 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "CardParkingOnDemandQuotePayment")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CardParkingOnDemandQuotePaymentResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CardParkingOnDemandQuotePaymentResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(CardParkingOnDemandQuotePaymentResponseDto))]
        public async Task<ActionResult> CardParkingOnDemandQuotePaymentAsync([FromBody] CardParkingOnDemandPaymentRequestDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new CardParkingOnDemandQuotePaymentResponseDto(), false, 400, "El modelo no es valido", string.Empty));

            try
            {
                var response = await this._pwCardParkingOnDemandQuotePaymentBusiness.CardParkingOnDemandQuotePaymentBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 001 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "CardParkingOnDemandQuotePaymentAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new CardParkingOnDemandQuotePaymentResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }


        /// <summary>
        /// Ejecuta operacion de debito TDC/TDB
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "PaymentOperation")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(PaymentOperationResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(PaymentOperationResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(PaymentOperationResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(PaymentOperationResponseDto))]
        public async Task<ActionResult> PaymentOperationAsync([FromBody] PaymentOperationRequestDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new PaymentOperationResponseDto(), false, 400, "El modelo no es valido", string.Empty));

            try
            {
                var response = await this._pwPayment.PaymentBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else if (response.httpCode == 404)
                    return NotFound(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 002 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "PaymentOperationAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new PaymentOperationResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }

        /// <summary>
        /// [GET] Consulta las transacciones diferidas pendientes de un usuario
        /// </summary>
        /// <remarks>
        /// ## Descripción
        /// Endpoint para consultar las transacciones diferidas que se encuentran en estado pendiente
        /// (con status "ERROR" y no canceladas directamente) para un usuario específico.
        /// 
        /// ## Identificación del Usuario
        /// El usuario puede ser identificado mediante uno de los siguientes parámetros:
        /// - **cognitoUserId**: ID único del usuario en Amazon Cognito (UUID o string identificador)
        /// - **userMaasAppId**: ID numérico interno del usuario en la base de datos MAAS
        /// 
        /// ⚠️ **Nota**: Se requiere proporcionar al menos UNO de los dos identificadores.
        /// 
        /// ## Flujo del Proceso
        /// 1. Valida que al menos un identificador esté presente
        /// 2. Busca el usuario en el sistema (si se proporciona userMaasAppId)
        /// 3. Consulta las transacciones con status "ERROR" y DirectCancel=false
        /// 4. Retorna la lista ordenada por fecha de creación (si hay múltiples resultados)
        /// 
        /// ## Ejemplos de Uso
        /// 
        /// ### Ejemplo 1: Usando cognitoUserId
        /// ```http
        /// GET /api/[controller]/RetrieveDeferredTransactionPending?cognitoUserId=us-east-1:abc123-def456
        /// ```
        /// 
        /// ### Ejemplo 2: Usando userMaasAppId  
        /// ```http
        /// GET /api/[controller]/RetrieveDeferredTransactionPending?userMaasAppId=12345
        /// ```
        /// 
        /// ```
        /// 
        /// ## Códigos de Respuesta
        /// | Código | Descripción | Escenario Típico |
        /// |--------|-------------|------------------|
        /// | 200 | ✅ Éxito | Transacciones encontradas y retornadas |
        /// | 400 | ❌ Bad Request | Parámetros inválidos o faltantes |
        /// | 404 | ❌ Not Found | Usuario no existe o no tiene transacciones pendientes |
        /// | 500 | ❌ Internal Error | Error inesperado en el servidor |
        /// 
        /// ## Estructura de la Respuesta Exitosa
        /// ```json
        /// {
        ///   "httpCode": 200,
        ///   "statusRequest": true,
        ///   "moreInformation": "Transacciones pendientes: 2",
        ///   "data": [
        ///     {
        ///       "pwDeferredTransactionId":3689,
        ///       "maasAppId":"2025123178965412",
        ///       "maasAppIdParent":null,
        ///       "moduleName":"Parking" ,
        ///       "deferredAmount" : 1500 ,
        ///       "deferredAmountFinal" : 1500
        ///     },
        ///     {
        ///       "pwDeferredTransactionId":5689,
        ///       "maasAppId":"2025102375395145",
        ///       "maasAppIdParent":"2025011025874169",
        ///       "moduleName":"Cabify" ,
        ///       "deferredAmount" : 4000 ,
        ///       "deferredAmountFinal" : 7500
        ///     }
        ///   ]
        /// }
        /// ```
        /// 
        /// ## Consideraciones Técnicas
        /// - **Ordenamiento**: Las transacciones se ordenan por CreateDate ascendente
        /// - **Filtros**: Solo se incluyen transacciones con status que contenga "ERROR" y DirectCancel=false
        /// - **Caché**: Es un endpoint GET, por lo tanto es cacheable
        /// - **Idempotencia**: Llamar múltiples veces con los mismos parámetros produce el mismo resultado
        /// </remarks>
        /// <param name="cognitoUserId">
        /// ID del usuario en Amazon Cognito.
        /// Formato típico:  UUID.
        /// Ejemplo: "c5e9d722-09aa-4bb9-a153-d783a6cea6a1"
        /// </param>
        /// <param name="userMaasAppId">
        /// ID numérico interno del usuario en la base de datos MAAS.
        /// Debe ser un número entero positivo mayor a 0.
        /// Ejemplo: 12345
        /// </param>
        /// <returns>
        /// Response unificado que incluye:
        /// - Código HTTP del negocio
        /// - Estado de la solicitud (true/false)
        /// - Mensaje descriptivo
        /// - Lista de transacciones pendientes (puede estar vacía)
        /// </returns>
        /// <response code="200">Transacciones consultadas exitosamente</response>
        /// <response code="400">
        /// Error de validación: 
        /// - No se proporcionó ningún identificador
        /// - userMaasAppId es menor o igual a 0
        /// </response>
        /// <response code="404">
        /// No encontrado:
        /// - Usuario no existe en el sistema
        /// - Usuario no tiene transacciones pendientes
        /// </response>
        /// <response code="500">Error interno del servidor (consulta logs para detalles)</response>
        [HttpGet(Name = "RetrieveDeferredTransactionPending")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RetrieveDeferredTransactionPendingResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RetrieveDeferredTransactionPendingResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(RetrieveDeferredTransactionPendingResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(RetrieveDeferredTransactionPendingResponseDto))]
        public async Task<ActionResult> RetrieveDeferredTransactionPendingAsync([FromQuery] string cognitoUserId = "", [FromQuery] long userMaasAppId = 0)
        {
            if (string.IsNullOrWhiteSpace(cognitoUserId) && userMaasAppId <= 0)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RetrieveDeferredTransactionPendingResponseDto(), false, 400, "Se requiere cognitoUserId o userMaasAppId", string.Empty));

            try
            {
                var response = await this._pwRetrieveDeferredTransactionPendingBusiness.PWRetrieveDeferredTransactionPending(cognitoUserId, userMaasAppId);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else if (response.httpCode == 400)
                    return BadRequest(response);
                else if (response.httpCode == 404)
                    return NotFound(response);
                else
                    return StatusCode(response.httpCode, response);

            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 003 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "RetrieveDeferredTransactionPendingAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RetrieveDeferredTransactionPendingResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }

        /// <summary>
        /// [POST] Procesa recobros manuales de transacciones diferidas
        /// </summary>
        /// <remarks>
        /// ## Descripción
        /// Endpoint para procesar **recobros manuales** de transacciones diferidas en estado ERROR 
        /// (máximo **10 registros** por solicitud).
        ///
        /// ## Validaciones Previas
        /// | Validación | Descripción |
        /// |------------|-------------|
        /// | **Job Activo** | Bloquea si está ejecutándose `JobPWTaskRecoveryPayment` |
        /// | **Ventana Crítica** | Bloquea si faltan ≤ 2 minutos para **8:00 AM** o **10:00 PM** |
        ///
        /// ## Flujo del Proceso
        /// 1. **Valida** existencia del registro en base de datos
        /// 2. **Verifica** tarjetas disponibles del cliente
        /// 3. **Procesa** según estado de la transacción:
        ///    ```
        ///    ERROR_CONFIRMED   → Confirma + Débito diferencia (si aplica)
        ///    ERROR_CANCELED    → Cancela + Nuevo débito
        ///    ERROR (otros)     → Nuevo débito directo
        ///    ```
        ///
        /// ## Ejemplos de Uso
        ///
        /// ### Ejemplo 1: Recobro exitoso único
        /// ```http
        /// POST /api/[controller]/RecoveryRequestClientAsync
        /// Content-Type: application/json
        ///
        /// {
        ///   "data": [
        ///     {
        ///       "pwDeferredTransactionId": 12345
        ///     }
        ///   ]
        /// }
        /// ```
        ///
        /// ### Ejemplo 2: Múltiples recobros (máx 10)
        /// ```http
        /// POST /api/[controller]/RecoveryRequestClientAsync
        /// Content-Type: application/json
        ///
        /// {
        ///   "data": [
        ///     { "pwDeferredTransactionId": 12345 },
        ///     { "pwDeferredTransactionId": 38901 }
        ///   ]
        /// }
        /// ```
        ///
        /// ## Respuesta Exitosa (200)
        /// ```json
        ///    {
        ///  "data": [
        ///    {
        ///      "pwDeferredTransactionIdRequest": 12345,
        ///      "maasAppIdRequest" :"2026012664601421"
        ///      "maasAppIdParentRequest" :""
        ///      "amountDebit": 3000,
        ///      "details": [
        ///        {
        ///          "pwDeferredTransactionId": 12345,
        ///          "maasAppId": "2026012664601421",
        ///          "maasAppIdParent": null,
        ///          "pwResponseTransactionId": "55173",
        ///          "parentPwTransactionId": null,
        ///          "order_uuid": "323EB062-1654-4B2B-A58F-31DB3392C6E6",
        ///          "deferredAmount": 2000,
        ///          "deferredAmountFinal": 3000,
        ///          "deferredAmountDebit": 2000,
        ///          "confirm": true,
        ///          "cancel": false,
        ///          "createDate": "2026-01-26T16:25:59.603156",
        ///          "confirmationDate": "2026-01-26T16:27:14.9091497-04:00",
        ///          "status": "CONFIRMED_REQUEST_CLIENT",
        ///          "moduleName": "Parking",
        ///          "pwCustomercarId": 1523,
        ///          "code": 200,
        ///          "message": "OK"
        ///        },
        ///        {
        ///          "pwDeferredTransactionId": 12346,
        ///          "maasAppId": "2026012677277239",
        ///          "maasAppIdParent": "2026012664601421",
        ///          "pwResponseTransactionId": "55174",
        ///          "parentPwTransactionId": "55173",
        ///          "order_uuid": "3B98FD61-C940-44BF-8306-54E0E8BEE33A",
        ///          "deferredAmount": 1000,
        ///          "deferredAmountFinal": 1000,
        ///          "deferredAmountDebit": 1000,
        ///          "confirm": true,
        ///          "cancel": false,
        ///          "createDate": "2026-01-26T16:27:15.830809-04:00",
        ///          "confirmationDate": "2026-01-26T16:27:15.8304124-04:00",
        ///          "status": "CONFIRMED_REQUEST_CLIENT",
        ///          "moduleName": "Parking",
        ///          "pwCustomercarId": 1523,
        ///          "code": 200,
        ///          "message": "OK"
        ///        }
        ///      ]
        ///    },
        ///    {
        ///    "pwDeferredTransactionIdRequest": 38901,
        ///     "maasAppIdRequest" :""
        ///      "maasAppIdParentRequest" :""
        ///      "amountDebit": 0,
        ///      "details": [
        ///        {
        ///        "pwDeferredTransactionId": 0,
        ///          "maasAppId": null,
        ///          "maasAppIdParent": null,
        ///          "pwResponseTransactionId": null,
        ///          "parentPwTransactionId": null,
        ///          "order_uuid": null,
        ///          "deferredAmount": 0,
        ///          "deferredAmountFinal": null,
        ///          "deferredAmountDebit": null,
        ///          "confirm": false,
        ///          "cancel": false,
        ///          "createDate": "0001-01-01T00:00:00",
        ///          "confirmationDate": "0001-01-01T00:00:00",
        ///          "status": null,
        ///          "moduleName": null,
        ///          "pwCustomercarId": 0,
        ///          "code": 404,
        ///          "message": "El registro no existe en DB"
        ///        }
        ///      ]
        ///    }
        ///  ],
        ///  "statusRequest": true,
        ///  "httpCode": 200,
        ///  "httpMessage": null,
        ///  "moreInformation": "Proceso completado con exito."
        ///}
        /// ```
        ///
        /// ## Códigos de Respuesta
        /// | Código | Descripción | Escenario |
        /// |--------|-------------|-----------|
        /// | **200** | ✅ Éxito | Proceso completado (pueden haber errores parciales) |
        /// | **400** | ❌ Bad Request | Modelo inválido o sin datos |
        /// | **409** | ⚠️ Conflicto | Job corriendo / Ventana de tiempo restringida |
        /// | **422** | ❌ No procesable | Registros con datos inválidos |
        ///
        /// ## Consideraciones Técnicas
        /// - **Procesamiento**: Secuencial 
        /// - **Idempotencia**: Parcial - cada pago puede generar multiples transacciones
        /// - **Tiempo ejecución**: ~2-5 segundos por transacción
        /// </remarks>
        /// <param name="model">
        /// Lista de IDs de transacciones diferidas a recobrar.
        /// <para><b>Ejemplo:</b> <c>{ "data": [{ "pwDeferredTransactionId": 12345 }] }</c></para>
        /// </param>
        /// <returns>
        /// Response unificado con:
        /// - Estado general del proceso
        /// - Detalle por cada transacción procesada
        /// </returns>
        /// <response code="200">Proceso completado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="409">Conflicto temporal (job/ventana)</response>
        /// <response code="422">Entidad no procesable</response>
        [HttpPost(Name = "RecoveryRequestClientAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RecoveryRequestClientResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RecoveryRequestClientResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(RecoveryRequestClientResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.Conflict, Type = typeof(RecoveryRequestClientResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.UnprocessableEntity, Type = typeof(RecoveryRequestClientResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(RecoveryRequestClientResponseDto))]
        public async Task<ActionResult> RecoveryRequestClientAsync([FromBody] RecoveryRequestClientRequestDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RecoveryRequestClientResponseDto(), false, 400, "El modelo no es valido", string.Empty));

            try
            {
                var response = await this._pwRecoveryRequestClientBusiness.RecoveryRequestClientAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else if (response.httpCode == 404)
                    return NotFound(response);
                else if (response.httpCode == 409)
                    return Conflict(response);
                else if (response.httpCode == 422)
                    return UnprocessableEntity(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 004 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "RecoveryRequestClientAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RecoveryRequestClientResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }

    }
}
