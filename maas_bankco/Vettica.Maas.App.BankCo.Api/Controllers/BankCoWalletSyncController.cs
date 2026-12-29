using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Common.Utilities;
using Vettica.Maas.App.BankCo.Dtos.Application.Response;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Api.Controllers
{
    //// <summary>
    /// ESTE CONTROLADOR Y SUS METODOS VAN CONTRA API BANCOLOMBIA  -- BankCoWalletSyncController   
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BankCoWalletSyncController : ControllerBase
    {
        #region INICIALIZACION

        private readonly string _controllerName;
        private readonly ILogger<BankCoWalletSyncTermsController> _logger;
        IBankColombiaWSListProductBusiness _bankColombiaWSListProductBusiness;
        IBankColombiaWSEnrollmentRegisterBusiness _bankColombiaWSEnrollmentRegisterBusiness;

        public BankCoWalletSyncController(ILogger<BankCoWalletSyncTermsController> logger,
                                                 IBankColombiaWSListProductBusiness bankColombiaWSListProductBusiness,
                                                 IBankColombiaWSEnrollmentRegisterBusiness bankColombiaWSEnrollmentRegisterBusiness,
                                                 IHttpContextAccessor httpContextAccessor)
        {
            this._logger = logger;
            this._bankColombiaWSEnrollmentRegisterBusiness = bankColombiaWSEnrollmentRegisterBusiness;
            this._bankColombiaWSListProductBusiness = bankColombiaWSListProductBusiness;
            this._controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }

        #endregion

        /// <summary>
        /// Paso 1: Retorna el modelo de datos de la sincronizacion del producto
        /// </summary>
        ///  <param name="model"></param>
        /// <returns></returns>

        [HttpPost(Name = "WalletListProductSyncAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoWSWalletListProductResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> WalletListProductSyncAsync([FromBody] WSWalletListProductRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var response = await this._bankColombiaWSListProductBusiness.WalletListProductSyncAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/WalletListProductSyncAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }

        /// <summary>
        /// Paso 2: Retorna el modelo de datos del enrollment de  la billetera
        /// </summary>
        ///  <param name="model"></param>
        /// <returns></returns>

        [HttpPost(Name = "WalletEnrollmentRegisterSyncAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoWSEnrollmentRegisterResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> WalletEnrollmentRegisterSyncAsync([FromBody] WSEnrollmentRegisterRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var response = await this._bankColombiaWSEnrollmentRegisterBusiness.WalletEnrollmentRegisterSyncAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/WalletEnrollmentRegisterSyncAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }

    }
}
