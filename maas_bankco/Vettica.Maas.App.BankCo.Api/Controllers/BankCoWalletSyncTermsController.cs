using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Common.Utilities;
using Vettica.Maas.App.BankCo.Dtos.Application.Response;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Api.Controllers
{
    /// <summary>
    /// ESTE CONTROLADOR Y SUS METODOS VAN CONTRA API BANCOLOMBIA EXCEPTO BankCoWalletSyncTermsController  
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BankCoWalletSyncTermsController : ControllerBase
    {
        #region INICIALIZACION

        private readonly string _controllerName;
        private readonly ILogger<BankCoWalletSyncTermsController> _logger;
        IBankColombiaWSRetrieveTermsBusiness _bankColombiaWSRetrieveTermsBusiness;
        IBankColombiaWSRegisterTermsBusiness _bankColombiaWSRegisterTermsBusiness;

        public BankCoWalletSyncTermsController (ILogger<BankCoWalletSyncTermsController> logger,
                                                IBankColombiaWSRetrieveTermsBusiness bankColombiaWSRetrieveTermsBusiness,
                                                IBankColombiaWSRegisterTermsBusiness bankColombiaWSRegisterTermsBusiness,
                                                IHttpContextAccessor httpContextAccessor)
        {
            this._logger = logger;
            this._bankColombiaWSRetrieveTermsBusiness = bankColombiaWSRetrieveTermsBusiness;
            this._bankColombiaWSRegisterTermsBusiness = bankColombiaWSRegisterTermsBusiness;
            this._controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }

        #endregion

        /// <summary>
        /// Paso 1: Retorna url y datos de terminos para la sincronizacion
        /// </summary>
        /// <returns></returns>

        [HttpGet(Name = "RetrieveTermsSyncAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoWSRetrieveTermsResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> RetrieveTermsSyncAsync()
        {
            var firmwareMobile = Request.Headers["Firmware"];
            if (string.IsNullOrEmpty(firmwareMobile))
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "Error en la solicitud", false, "400", "El firmwareMobil no puede ser vacio", "El firmwareMobil no puede ser vacio"));

            try
            {
                var response = await this._bankColombiaWSRetrieveTermsBusiness.RetrieveTermsSyncAsync(firmwareMobile);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/RetrieveTermsSyncAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }


        /// <summary>
        /// Paso 2: Retorna estado del registro de terminos
        /// </summary>
        /// <returns></returns>

        [HttpPost(Name = "RegisterTermsSyncAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoWSRegisterTermsResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> RegisterTermsSyncAsync([FromBody] WSRegisterTermsRequestDto model)
        {
            try
            {
                var response = await this._bankColombiaWSRegisterTermsBusiness.RegisterTermsSyncAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/RegisterTermsSyncAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }
    }
}
