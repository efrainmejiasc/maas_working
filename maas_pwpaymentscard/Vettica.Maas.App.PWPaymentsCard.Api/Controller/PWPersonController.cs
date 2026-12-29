using Microsoft.AspNetCore.Mvc;
using System.Net;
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
    public class PWPersonController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly ILogger<PWPersonController> _logger;
        private readonly IPWCreatePersonBusiness _pwCreatePersonBusiness;
        private readonly IPWRetrievePersonByDocumentBusiness _pwRetrievePersonByDocumenBusiness;
        private readonly IPWRetrievePersonByCognitoUserIdBusiness _pwRetrievePersonByCognitoBusiness;

        public PWPersonController(ILogger<PWPersonController> logger,
                                  IPWCreatePersonBusiness pwCreatePersonBusiness,
                                  IPWRetrievePersonByDocumentBusiness pwRetrievePersonByDocumentBusiness,
                                  IPWRetrievePersonByCognitoUserIdBusiness pwRetrievePersonByCognitoBusiness,
                                  IHttpContextAccessor httpContextAccessor)

        {
            this._logger = logger;
            this._pwCreatePersonBusiness = pwCreatePersonBusiness;
            this._pwRetrievePersonByDocumenBusiness = pwRetrievePersonByDocumentBusiness;
            this._pwRetrievePersonByCognitoBusiness = pwRetrievePersonByCognitoBusiness;
            this._controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }

        /// <summary>
        /// Crea una nueva persona en el sistema
        /// </summary>
        /// <remarks>
        /// Ejemplo de request:
        ///
        ///     POST /CreatePerson
        ///     {
        ///        "cognitoUserId": "123e4567-e89b-12d3-a456-426614174000",
        ///        "firstname": "Juan",
        ///        "lastname": "Pérez",
        ///        "ididentificationtype": "CC",
        ///        "identification": "12345678",
        ///        "email": "juan.perez@example.com",
        ///        "phone": "3091145678901"
        ///     }
        ///
        /// </remarks>
        /// <param name="model">Datos de la persona a crear</param>
        /// <returns>Resultado de la operación</returns>
        /// <response code="200">Persona creada exitosamente</response>
        /// <response code="400">Error en los datos proporcionados</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost(Name = "CreatePerson")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CreatePersonResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CreatePersonResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(CreatePersonResponseDto))]
        public async Task<ActionResult> CreatePersonAsync([FromBody] CreatePersonRequestDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new CreatePersonResponseDto(), false, 400, "El modelo no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwCreatePersonBusiness.CreatePersonBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 001 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "CreatePersonAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new CreatePersonResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }

        /// <summary>
        /// Devuelve Informacion de  Persona por Numero de Documento
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "RetrievePersonByDocumentNumber")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(PWRetrievePersonByDocumentNumberResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(PWRetrievePersonByDocumentNumberResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(PWRetrievePersonByDocumentNumberResponseDto))]
        public async Task<ActionResult> RetrievePersonByDocumentNumberAsync([FromBody] RetrievePersonByDocumentNumberRequestDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new PWRetrievePersonByDocumentNumberResponseDto(), false, 400, "El modelo no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwRetrievePersonByDocumenBusiness.RetrievePersonByDocumentNumberBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 002 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "RetrievePersonByDocumentNumberAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new PWRetrievePersonByDocumentNumberResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }


        /// <summary>
        /// Devuelve Informacion de  Persona por  CognitoUserId
        /// </summary>
        /// <param name="cognitoUserId"></param>
        /// <returns></returns>
        [HttpGet("{cognitoUserId}", Name = "RetrievePersonByCognitoUserId")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RetrievePersonByCognitoResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RetrievePersonByCognitoResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(RetrievePersonByCognitoResponseDto))]
        public async Task<ActionResult> RetrievePersonByCognitoUserIdAsync(string cognitoUserId)
        {
            if (string.IsNullOrEmpty(cognitoUserId))
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RetrievePersonByCognitoResponseDto(), false, 400, "El cognitoUserId no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwRetrievePersonByCognitoBusiness.RetrievePersonByCognitoUserIdAsync(cognitoUserId);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return NotFound(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 003 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "RetrievePersonByCognitoUserIdAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RetrievePersonByCognitoResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }
    }
}
