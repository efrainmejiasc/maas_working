using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.BankCo.Api.Attributes;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Common.Application;
using Vettica.Maas.App.BankCo.Common.Utilities;
using Vettica.Maas.App.BankCo.Constants;
using Vettica.Maas.App.BankCo.Dtos.Application.Response;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Api.Controllers
{
    //// <summary>
    /// ESTE CONTROLADOR Y SUS METODOS VAN CONTRA API BANCOLOMBIA  -- BankCoWalletSyncCustomerController   
    /// </summary>
    /// 
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BankCoWalletSyncCustomerController : ControllerBase
    {
        #region INICIALIZACION

        private readonly string _controllerName;
        private readonly ILogger<BankCoWalletSyncCustomerController> _logger;
        private readonly IBankColombiaMaxAlmNumber _bankColombiaMaxAlmNumber;
        private readonly IBankColombiaWSValidateCustomerBusiness _bankColombiaWSValidateCustomerBusiness;
        private readonly IBankColombiaWSAuthenticateCustomerBusiness _bankColombiaWSAuthenticateCustomerBusiness;
        public BankCoWalletSyncCustomerController(ILogger<BankCoWalletSyncCustomerController> logger, 
                                                  IBankColombiaWSValidateCustomerBusiness bankColombiaWSValidateCustomerBusiness,
                                                  IBankColombiaWSAuthenticateCustomerBusiness bankColombiaWSAuthenticateCustomerBusiness,
                                                  IHttpContextAccessor httpContextAccessor,
                                                  IBankColombiaMaxAlmNumber bankColombiaMaxAlmNumber)
        {
            this._logger = logger;
            this._bankColombiaWSValidateCustomerBusiness = bankColombiaWSValidateCustomerBusiness;
            this._bankColombiaWSAuthenticateCustomerBusiness = bankColombiaWSAuthenticateCustomerBusiness;
            this._controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
            this._bankColombiaMaxAlmNumber = bankColombiaMaxAlmNumber;
        }

        #endregion



        /// <summary>
        /// Paso 1: Valida tipo y numero de identificacion
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>

        [RequireHeader(AppConstants.CognitoUserIdHeaderName)]
        [HttpPost(Name = "WalletSynCustomerValidateAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoWSCustomerValidateResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> WalletSynCustomerValidateAsync([FromBody] WSCustomerValidateRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var restrictionAlm = await this._bankColombiaMaxAlmNumber.GetNumberAlmByFirmwareMobile(model.firmwareMobil);
                if (restrictionAlm)
                {
                    var restriction = new BankCoWSCustomerValidateResponseDto()
                    {
                        responseCode = 422,
                        httpCode = "422",
                        httpMessage = "El firmware excede la restriccion para sincronizacion del ALM"
                    };

                    return StatusCode(500, restriction);
                }

                var objValidacion = ValidateModelsConditions.ValidateDocumentType(model.data.customer.identification.type);
                if (objValidacion != "OK")
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(400, objValidacion, false));

                var response = await this._bankColombiaWSValidateCustomerBusiness.WalletSyncCustomerValidateAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 001- Path: {_controllerName}/WalletSynCustomerValidateAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }

        /// <summary>
        /// Paso 2: Autentica al cliente Bancolombia
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>

        [HttpPost(Name = "WalletSynCustomerAuthenticateAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoWSCustomerAuthenticateResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> WalletSynCustomerAuthenticateAsync([FromBody] WSCustomerAuthenticateRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var response = await this._bankColombiaWSAuthenticateCustomerBusiness.WalletSyncCustomerAuthenticateAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 002 - Path: {_controllerName}/WalletSynCustomerAuthenticateAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }

    }
}
