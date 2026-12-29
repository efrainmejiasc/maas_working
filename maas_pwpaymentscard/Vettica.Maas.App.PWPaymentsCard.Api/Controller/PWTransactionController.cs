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
    public class PWTransactionController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly ILogger<PWTransactionController> _logger;
        private readonly IPWCreateTransactionBusiness _pwCreateTransactionBusiness;
        private readonly IPWReverseTransactionBusiness _pwReverseTransactionBusiness;
        private readonly IPWRetrieveTransactionBusiness _pwRetrieveTransactionBusiness;
        private readonly IPWRetrieveAllTransactionStatusesBusiness _pwRetrieveAllTransactionStatusesBusiness;

        public PWTransactionController(ILogger<PWTransactionController> logger,
                                       IPWCreateTransactionBusiness pwCreateTransactionBusiness,
                                       IPWReverseTransactionBusiness pwReverseTransactionBusiness,
                                       IHttpContextAccessor httpContextAccessor,
                                       IPWRetrieveTransactionBusiness pwRetrieveTransactionBusiness,
                                       IPWRetrieveAllTransactionStatusesBusiness pwRetrieveAllTransactionStatusesBusiness)
        {
            this._logger = logger;
            this._pwCreateTransactionBusiness = pwCreateTransactionBusiness;
            this._pwReverseTransactionBusiness = pwReverseTransactionBusiness;
            this._pwRetrieveTransactionBusiness = pwRetrieveTransactionBusiness;
            this._pwRetrieveAllTransactionStatusesBusiness = pwRetrieveAllTransactionStatusesBusiness;
            this._controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();

        }

        /// <summary>
        /// Crear Transaccion 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "CreateTransaction")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CreateTransactionResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CreateTransactionResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(CreateTransactionResponseDto))]
        public async Task<ActionResult> CreateTransactionAsync([FromBody] CreateTransactionRequestDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new CreateTransactionResponseDto(), false, 400, "El modelo no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwCreateTransactionBusiness.CreateTransactionBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 001 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "CreateTransactionAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new CreateTransactionResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }

        /// <summary>
        /// Reversar Transaccion
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "ReverseTransaction")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(PWReverseTransactionResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(ReverseTransactionResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(ReverseTransactionResponseDto))]
        public async Task<ActionResult> ReverseTransactionAsync([FromBody] ReverseTransactionRequestDto model)
        {
            if (model == null)
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new ReverseTransactionResponseDto(), false, 400, "El modelo no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwReverseTransactionBusiness.ReverseTransactionBusinessAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 002 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "ReverseTransactionAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new ReverseTransactionResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }


        /// <summary>
        /// Obtener informacion de transaccion por ID
        /// </summary>
        /// <param name="transactionId"></param>
        /// <param name="cognitoUserId"></param>
        /// <returns></returns>
        [HttpGet("{transactionId}/{cognitoUserId}", Name = "RetrieveTransaction")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(PWRetrieveTransactionResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(PWRetrieveTransactionResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(PWRetrieveTransactionResponseDto))]
        public async Task<ActionResult> RetrieveTransactionAsync(string transactionId, string cognitoUserId)
        {
            if (string.IsNullOrEmpty(transactionId))
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new PWRetrieveTransactionResponseDto(), false, 400, "transactionId  no puede ser vacio", string.Empty));

            try
            {
                var response = await this._pwRetrieveTransactionBusiness.RetrieveTransactionBusinessAsync(transactionId, cognitoUserId);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 003 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "RetrieveTransactionAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new PWRetrieveTransactionResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }

        /// <summary>
        /// Obtener estado de todas las transacciones
        /// </summary>
        /// <returns></returns>
        [HttpGet(Name = "RetrieveAllTransactionStatuses")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(PWRetrieveAllTransactionStatusesResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(PWRetrieveAllTransactionStatusesResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(PWRetrieveAllTransactionStatusesResponseDto))]
        public async Task<ActionResult> RetrieveAllTransactionStatusesAsync()
        {
            try
            {
                var response = await this._pwRetrieveAllTransactionStatusesBusiness.RetrieveAllTransactionStatusesBusinessAsync();
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                var requestId = RequestIdMiddleware.Current ?? "unknown";
                this._logger.LogError(ex, "ERROR 004 - Path: {Controller}/{Action} | RequestId: {RequestId}", _controllerName, "RetrieveAllTransactionStatusesAsync", requestId);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new PWRetrieveAllTransactionStatusesResponseDto(), false, 500, ex.Message, string.Empty));
            }
        }

    }
}
