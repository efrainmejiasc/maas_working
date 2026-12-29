using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;
using Vettica.Maas.App.PWPaymentsCard.Business.Business;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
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
    public class PWCardController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly ILogger<PWCardController> _logger;
        private readonly IPWTokenizationRuleValidatorBusiness _pwTokenizeCustomerCardBusiness;
        private readonly IPWCreateOrderTcClientBusiness _pwCreateOrderTcClientBusiness;
        private readonly IPWExecuteOrderTcClientBusiness _pwExecuteOrderTcClientBusiness;
        private readonly IPWRetrieveCardClientBusiness _pwRetrieveCardClientBusiness;
        private readonly IPWRemoveCardClientBusiness _pwRemoveCardClientBusiness;
        private readonly IPWDisableCardBusiness _pwDisableCardBusiness;
        private readonly IPWUpdateDefaultCardBusiness _pwUpdateDefaultCardBusiness;
        private readonly IPWRestriction_AddCardBusiness _pwRestrictionAddCardBusiness;
        private readonly IPWBinCardTypeBusiness _binCardTypeBusiness;
        public PWCardController(ILogger<PWCardController> logger,
                                IPWTokenizationRuleValidatorBusiness pwTokenizeCustomerCardBusiness,
                                IPWCreateOrderTcClientBusiness pwCreateOrderTcClientBusiness,
                                IPWExecuteOrderTcClientBusiness pwExecuteOrderTcClientBusiness,
                                IPWRetrieveCardClientBusiness pwRetrieveCardClientBusiness,
                                IPWRemoveCardClientBusiness pwRemoveCardClientBusiness,
                                IPWDisableCardBusiness pwDisableCardBusiness,
                                IHttpContextAccessor httpContextAccessor,
                                IPWUpdateDefaultCardBusiness pwUpdateDefaultCardBusiness,
                                IPWRestriction_AddCardBusiness pwRestrictionAddCardBusiness,
                                IPWBinCardTypeBusiness binCardTypeBusiness)
        {
            this._logger = logger;
            this._pwTokenizeCustomerCardBusiness = pwTokenizeCustomerCardBusiness;
            this._pwCreateOrderTcClientBusiness = pwCreateOrderTcClientBusiness;
            this._pwExecuteOrderTcClientBusiness = pwExecuteOrderTcClientBusiness;
            this._pwRetrieveCardClientBusiness = pwRetrieveCardClientBusiness;
            this._pwRemoveCardClientBusiness = pwRemoveCardClientBusiness;
            this._pwDisableCardBusiness = pwDisableCardBusiness;
            this._pwUpdateDefaultCardBusiness = pwUpdateDefaultCardBusiness;
            this._pwRestrictionAddCardBusiness = pwRestrictionAddCardBusiness;
            this._binCardTypeBusiness = binCardTypeBusiness;
            this._controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }


        /// <summary>
        /// Tokenizar tarjeta
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "TokenizeCustomerCard")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(PWTokenizeCustomerCardResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(PWTokenizeCustomerCardResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(PWTokenizeCustomerCardResponseDto))]
        public async Task<ActionResult> TokenizeCustomerCardAsync([FromBody] TokenizeCustomerCardRequestDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new PWTokenizeCustomerCardResponseDto(), false, 400, "El modelo no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwTokenizeCustomerCardBusiness.TokenizeCustomerCardBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 001 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "TokenizeCustomerCardAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new PWTokenizeCustomerCardResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }

        /// <summary>
        /// Crear orden para tarjeta 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "CreateOrderTcClient")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(PWCreateOrderTcClientResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(PWCreateOrderTcClientResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(PWCreateOrderTcClientResponseDto))]
        public async Task<ActionResult> CreateOrderTcClientAsync([FromBody] CreateOrderTcClientRequestDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new PWCreateOrderTcClientResponseDto(), false, 400, "El modelo no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwCreateOrderTcClientBusiness.CreateOrderTcClientBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 002 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "CreateOrderTcClientAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new PWCreateOrderTcClientResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }

        /// <summary>
        /// Ejecutar orden para tarjeta 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "ExecuteOrderTcClient")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(ExecuteOrderTcClientResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(ExecuteOrderTcClientResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(ExecuteOrderTcClientResponseDto))]
        public async Task<ActionResult> ExecuteOrderTcClientAsync([FromBody] ExecuteOrderTcClientRequestDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new ExecuteOrderTcClientResponseDto(), false, 400, "El modelo no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwExecuteOrderTcClientBusiness.ExecuteOrderTcClientBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 003 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "ExecuteOrderTcClientAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new ExecuteOrderTcClientResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }


        /// <summary>
        /// Desactivar tarjeta del cliente dentro de PaymentsWay
        /// </summary>
        /// <param name="idCard"></param>
        /// <param name="cognitoUserId"></param>
        /// <returns></returns>
        [HttpGet("{idCard}/{cognitoUserId}", Name = "DisableCard")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(PWDisableCardResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(PWDisableCardResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(PWDisableCardResponseDto))]
        public async Task<ActionResult> DisableCardAsync(string idCard, string cognitoUserId)
        {
            if (string.IsNullOrEmpty(idCard))
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new PWDisableCardResponseDto(), false, 400, "TransactionId  no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwDisableCardBusiness.DisableCardBusinessAsync(idCard, cognitoUserId);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 004 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "DisableCardAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new PWDisableCardResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }


        /// <summary>
        /// Devuelve listas de tarjetas del cliente de MaasApp
        /// </summary>
        /// <param name="cognitoUserId">ID del usuario en Cognito</param>
        /// <param name="cardType">Tipo de tarjeta (opcional)</param>
        /// <returns>Lista de tarjetas del cliente</returns>
        [HttpGet("{cognitoUserId}/{cardType?}", Name = "RetrieveCardClient")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RetrieveCardClientModuleResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RetrieveCardClientModuleResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(RetrieveCardClientModuleResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(RetrieveCardClientModuleResponseDto))]
        public async Task<ActionResult> RetrieveCardClientAsync(string cognitoUserId, string cardType = "")
        {
            if (string.IsNullOrEmpty(cognitoUserId))
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RetrieveCardClientModuleResponseDto(), false, 400, "CognitoUserId  no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwRetrieveCardClientBusiness.RetrieveCardClientAsync(cognitoUserId, cardType);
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
                this._logger.LogError(ex, "ERROR 005 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "RetrieveCardClientAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RetrieveCardClientModuleResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }


        /// <summary>
        ///  Desactiva tarjeta del cliente de MaasApp
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "RemoveCardClient")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RemoveCardClientResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RemoveCardClientResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(RemoveCardClientResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(RemoveCardClientResponseDto))]
        public async Task<ActionResult> RemoveCardClientAsync([FromBody] RemoveCardClientRequestDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RemoveCardClientResponseDto(), false, 400, "El modelo no es valido", string.Empty));

            try
            {
                var response = await this._pwRemoveCardClientBusiness.RemoveCardAsync(model);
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
                this._logger.LogError(ex, "ERROR 006 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "RemoveCardClientAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RemoveCardClientResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }


        /// <summary>
        ///  Actualiza una tarjeta para hacer pagos por defecto
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "UpdateDefaultCard")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(UpdateDefaultCardResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(UpdateDefaultCardResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(UpdateDefaultCardResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(UpdateDefaultCardResponseDto))]
        public async Task<ActionResult> UpdateDefaultCardAsync([FromBody] UpdateDefaultCardRequestDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new UpdateDefaultCardResponseDto(), false, 400, "El modelo no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwUpdateDefaultCardBusiness.UpdateDefaultCardBusinessAsync(model);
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
                this._logger.LogError(ex, "ERROR 007 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "UpdateDefaultCardAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new UpdateDefaultCardResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }



        /// <summary>
        /// Validar restricciones de tarjetas
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "ValidateRestrictionAddCustomerCard")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.UnprocessableEntity, Type = typeof(CommonPropertyResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(CommonPropertyResponseDto))]
        public async Task<ActionResult> ValidateRestrictionAddCustomerCardAsync([FromBody] RestrictionAddCardRequestDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 400, "El modelo no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwRestrictionAddCardBusiness.RestrictionAddCardAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else if (response.httpCode == 422)
                    return UnprocessableEntity(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 008 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "ValidateRestrictionAddCustomerCardAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new CommonPropertyResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }


        /// <summary>
        /// [GET] Consulta el tipo de tarjeta (Crédito/Débito) a partir del BIN o identificador de la tarjeta.
        /// </summary>
        /// <remarks>
        /// ## Descripción
        /// Endpoint utilizado para determinar el tipo de tarjeta (Crédito o Débito) a partir 
        /// de un identificador numérico asociado a la tarjeta (por ejemplo, BIN o 6 primeros dígitos).
        /// 
        /// El servicio consulta la capa de negocio correspondiente y retorna información 
        /// estandarizada sobre el tipo de producto de la tarjeta, junto con metadatos de la operación.
        /// 
        /// ## Parámetros de Entrada
        /// - **identificationNumber**: Cadena numérica que representa el identificador de la tarjeta.
        ///   Generalmente corresponde al BIN 0 primeros 6 dígitos .
        /// 
        /// ⚠️ **Nota**:
        /// - El parámetro `identificationNumber` no puede ser nulo ni vacío.
        /// - Si el valor no cumple las validaciones mínimas, se retornará un error 400 (Bad Request).
        /// 
        /// ## Flujo del Proceso
        /// 1. Valida que `identificationNumber` no sea nulo ni vacío.
        /// 2. Invoca la capa de negocio `_binCardTypeBusiness.BinCardTypeAsync` con el identificador recibido.
        /// 3. Si la respuesta de negocio tiene código HTTP entre 200 y 299, se retorna como 200 OK.
        /// 4. Si la respuesta de negocio indica error de validación/regla, se retorna 400 Bad Request con el detalle.
        /// 5. Ante cualquier excepción no controlada, se registra el error y se retorna 500 Internal Server Error.
        /// 
        /// ## Códigos de Respuesta
        /// | Código | Descripción        | Escenario Típico                                      |
        /// |--------|--------------------|--------------------------------------------------------|
        /// | 200    | ✅ Éxito           | Tipo de tarjeta consultado correctamente              |
        /// | 400    | ❌ Bad Request     | `identificationNumber` vacío o error de negocio       |
        /// | 500    | ❌ Internal Error  | Error inesperado al consultar el tipo de tarjeta      |
        /// 
        /// ## Ejemplo de Uso
        /// ```http
        /// GET /api/PWCardController/BinCardType/4573934123
        /// ```
        /// 
        /// ## Estructura de la Respuesta Exitosa (Ejemplo)
        /// ```json
        /// {
        ///   "httpCode": 200,
        ///   "statusRequest": true,
        ///   "moreInformation": "Tipo de tarjeta consultado exitosamente",
        ///   "data": {
        ///     "bin" : 4573934123,
        ///     "tipo_producto": "credito"
        ///   }
        /// }
        /// ```
        /// 
        /// ## Consideraciones Técnicas
        /// - Es un endpoint **GET**, por lo tanto es potencialmente cacheable según la infraestructura.
        /// - La validación de negocio (tipo de producto, marcas soportadas, etc.) se delega a la capa de negocio.
        /// - El manejo de errores genéricos se unifica retornando 500 con un mensaje estándar.
        /// </remarks>
        /// <param name="identificationNumber">
        /// Identificador de la tarjeta (usualmente el BIN o 6 primeros dígitos).
        /// No puede ser nulo ni vacío.
        /// Ejemplo: 4573934123
        /// </param>
        /// <returns>
        /// Respuesta unificada que incluye:
        /// - Código HTTP de negocio (`httpCode`)
        /// - Estado de la solicitud (`statusRequest`)
        /// - Mensaje descriptivo (`moreInformation`)
        /// - Objeto con la información del tipo de tarjeta (`data`)
        /// </returns>
        /// <response code="200">Tipo de tarjeta consultado exitosamente</response>
        /// <response code="400">
        /// Error de validación:
        /// - El identificador de la tarjeta es nulo o vacío
        /// - La capa de negocio retorna un error de regla de negocio
        /// </response>
        /// <response code="500">Error interno del servidor (revisar logs para más detalles)</response>

        [HttpGet("{identificationNumber}", Name = "BinCardType")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(PWBinCardTypeResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(PWBinCardTypeResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(PWBinCardTypeResponseDto))]
        public async Task<ActionResult> BinCardTypeAsync(string identificationNumber)
        {
            if (string.IsNullOrEmpty(identificationNumber))
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new PWDisableCardResponseDto(), false, 400, "El identificador de la tarjeta  no puede ser vacio", string.Empty));

            try
            {
                var response = await this._binCardTypeBusiness.BinCardTypeAsync(identificationNumber);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 009 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "BinCardTypeAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new PWBinCardTypeResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }


    }
}
