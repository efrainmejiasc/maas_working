using Microsoft.AspNetCore.Http;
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
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MTSessionController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly ILogger<MTSessionController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IRetrieveSessionInfoBusiness _retrieveSessionInfoBusiness;

        public MTSessionController(ILogger<MTSessionController> logger,
                                   IGetPlaceBusiness getPlaceBusiness,
                                   IHttpContextAccessor httpContextAccessor,
                                   IGetPlaceByIdBusiness getPlaceByIdBusiness,
                                   IRetrieveSessionInfoBusiness retrieveSessionInfoBusiness)
        {
            this._logger = logger;
            this._httpContextAccessor = httpContextAccessor;
            this._retrieveSessionInfoBusiness=retrieveSessionInfoBusiness;
            this._controllerName = _httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }

        /// <summary>
        ///  Consulta información de sesiones de parking
        /// </summary>
        /// <remarks>
        /// ## 📋 Descripción
        /// Busca información de sesiones finalizadas de parking por lista de IDs (maasAppId).
        /// 
        /// ## 📝 Ejemplos de Request
        /// 
        /// **Request 1 - Consulta simple:**
        /// ```json
        /// {
        ///   "data": [
        ///     { "maasAppId": "2026011675315985", "maasAppIdParent": null },
        ///     { "maasAppId": "2026011613547895", "maasAppIdParent": "" }
        ///   ]
        /// }
        /// ```
        /// 
        /// **Request 2 - Con IDs alternativos:**
        /// ```json
        /// {
        ///   "data": [
        ///     { "maasAppId": "2025123178965412" ,"maasAppIdParent": "2025011036978945"},
        ///     { "maasAppId": "2025102375395145", "maasAppIdParent": "2025011025874169" }
        ///   ]
        /// }
        /// ```
        /// 
        /// ## 📦 Ejemplos de Response
        /// 
        /// **Response 200 - Éxito (sesiones encontradas y no encontradas):**
        /// ```json
        /// {
        ///   "httpCode": 200,
        ///   "statusRequest": true,
        ///   "moreInformation": "Success",
        ///   "data": [
        ///     {
        ///       "totalAmount": 150.00,
        ///       "amountBase": 127.50,
        ///       "commission": 22.50,
        ///       "details": {
        ///         "maasAppId": "2026011645698745",
        ///         "maasAppIdParent": null,
        ///         "code": 200
        ///       }
        ///     },
        ///     {
        ///       "details": {
        ///         "maasAppId": "2026011632145678",
        ///         "maasAppIdParent": "2026011636554789",
        ///         "code": 404
        ///       }
        ///     }
        ///   ]
        /// }
        /// ```
        /// 
        /// **Response 400 - Request inválido:**
        /// ```json
        /// {
        ///   "httpCode": 400,
        ///   "statusRequest": false,
        ///   "moreInformation": "Solicitud invalida",
        ///   "data": null
        /// }
        /// ```
        /// 
        /// ## ⚙️ Detalles Técnicos
        /// - **Método:** POST (necesario por estructura compleja del request)
        /// - **Lógica de búsqueda:** maasAppId → maasAppIdParent (fallback)
        /// - **Códigos en `details.code`:** 200=Encontrado, 404=No encontrado
        /// - **Cálculos:** Incluye totalAmount, amountBase y commission automáticamente
        /// 
        /// ## ⚠️ Validaciones
        /// - Request no puede ser null
        /// - Lista `data` no puede estar vacía
        /// - Cada item debe tener al menos un ID válido
        /// </remarks>
        [HttpPost(Name = "RetrieveSessionInfo")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RetrieveSessionInfoResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RetrieveSessionInfoResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(RetrieveSessionInfoResponseDto))]
        public async Task<ActionResult> RetrieveSessionInfoAsync([FromBody] RetrieveSessionInfoRequestDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RetrieveSessionInfoResponseDto(), false, 400, "El modelo no puede ser vacio"));

            try
            {
                var response = await this._retrieveSessionInfoBusiness.RetrieveSessionInfoBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 001 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "RetrieveSessionInfoAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RetrieveSessionInfoResponseDto(), false, 500, ex.Message));
            }
        }
    }
}
