using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;
using Vettica.Maas.App.BankCo.Api.Attributes;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Common.Utilities;
using Vettica.Maas.App.BankCo.Constants;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.Application.Response;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Api.Controllers
{
    /// <summary>
    /// ESTE CONTROLADOR Y SUS METODOS VAN CONTRA API BANCOLOMBIA EXCEPTO RetrieveTransfersMovementsBetweenAccountsAsync -- BankCoWalletPaymentsController  pagos de la Billetera
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BankCoWalletPaymentsController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly ILogger<BankCoWalletPaymentsController> _logger;
        private readonly IBankColombiaTransfersBetweenAccountsBusiness _bankCoTransfersBetweenAccountsBusiness;
        private readonly IBankColombiaAccountsTransfersVoidBusiness _bankColombiaAccountsTransfersVoidBusiness;
        IBankColombiaTransfersMovementsBetweenAccountsBusiness _bankColombiaTransfersMovementsBetweenAccountsBusiness;


        public BankCoWalletPaymentsController(ILogger<BankCoWalletPaymentsController> logger,
                                              IBankColombiaTransfersBetweenAccountsBusiness bankCoTransfersBetweenAccountsBusiness,
                                              IBankColombiaAccountsTransfersVoidBusiness bankColombiaAccountsTransfersVoidBusiness,
                                              IBankColombiaTransfersMovementsBetweenAccountsBusiness bankColombiaTransfersMovementsBetweenAccountsBusiness,
                                              IHttpContextAccessor httpContextAccessor)
        {
            this._logger = logger;
            this._bankCoTransfersBetweenAccountsBusiness = bankCoTransfersBetweenAccountsBusiness;
            this._bankColombiaAccountsTransfersVoidBusiness = bankColombiaAccountsTransfersVoidBusiness;
            this._bankColombiaTransfersMovementsBetweenAccountsBusiness = bankColombiaTransfersMovementsBetweenAccountsBusiness;
            this._controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }


        /// <summary>
        /// Permite realizar la transferencia entre cuentas  
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [RequireHeader(AppConstants.CognitoUserIdHeaderName)]
        [HttpPost(Name = "TransfersBetweenAccountsAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoTransfersBetweenAccountsResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> TransfersBetweenAccountsAsync([FromBody] TransfersBetweenAccountsRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var response = await this._bankCoTransfersBetweenAccountsBusiness.TransfersBetweenAccountsBusinessAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation,0,response.trackingIdBanco));
                

            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/TransfersBetweenAccountsAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, "ERROR INTERNO MAASAPP: " + $"StackTrace: { ex.StackTrace}  -  ErrorMensaje: { ex.Message}" , false));
            }
        }

        /// <summary>
        /// Permite realizar la transferencia entre cuentas  
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [RequireHeader(AppConstants.CognitoUserIdHeaderName)]
        [HttpPost(Name = "TransmiTransfersBetweenAccountsAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoTransfersBetweenAccountsResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> TransmiTransfersBetweenAccountsAsync([FromBody] TransfersBetweenAccountsRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var response = await this._bankCoTransfersBetweenAccountsBusiness.TransmiTransfersBetweenAccountsBusinessAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation, 0, response.trackingIdBanco));


            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/TransfersBetweenAccountsAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, "ERROR INTERNO MAASAPP: " + $"StackTrace: {ex.StackTrace}  -  ErrorMensaje: {ex.Message}", false));
            }
        }


        /// <summary>
        /// Permite cancelar la transferencia entre cuentas
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "AccountsTransfersVoidAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoAccountsTransfersVoidResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> AccountsTransfersVoidAsync([FromBody] AccountsTransfersVoidRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var response = await this._bankColombiaAccountsTransfersVoidBusiness.AccountsTransfersVoidBusinessAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 002 - Path: {_controllerName}/AccountsTransfersVoidAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }

        /// <summary>
        /// Retorna ultimos diez movimientos de transferencias
        /// </summary>
        /// <param name="relationShipId"></param>
        /// <param name="voidedTransaction"></param>
        /// <returns></returns>

        [HttpGet("{relationShipId}/{voidedTransaction}", Name = "RetrieveTransfersMovementsBetweenAccountsAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(List<BankCoTransfersMovementsBetweenAccountsResponseDto>))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> RetrieveTransfersMovementsBetweenAccountsAsync(string relationShipId, bool voidedTransaction = false)
        {
            if (string.IsNullOrEmpty(relationShipId))
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El parametro relationShipId no puede ser vacio", false));

            try
            {
                var modelresponse = new List<BankCoTransfersMovementsBetweenAccountsResponseDto>();
                modelresponse = await this._bankColombiaTransfersMovementsBetweenAccountsBusiness.RetrieveTransfersMovementsBetweenAccountsAsync(voidedTransaction,relationShipId);
                return Ok(modelresponse);
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 003 - Path: {_controllerName}/RetrieveTransfersMovementsBetweenAccountsAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }



     
    }
}

