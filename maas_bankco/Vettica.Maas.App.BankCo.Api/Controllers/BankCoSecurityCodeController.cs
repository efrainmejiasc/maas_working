using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.BankCo.Business.Interfaces.SecurityCodeController;
using Vettica.Maas.App.BankCo.Common.Utilities;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.Application.Response;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Api.Controllers
{
    /// <summary>
    /// ESTE CONTROLADOR Y SUS METODOS VAN CONTRA API BANCOLOMBIA  -- BankCoSecurityCodeController  
    /// </summary>
    /// 

    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BankCoSecurityCodeController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly IGenerateAndSendBusiness _bankColombiaSecurityCodeGenerateAndSendBusiness;
        private readonly IValidateBusiness _bankColombiaSecurityCodeValidateBusiness; 
        private readonly ILogger<BankCoSecurityCodeController> _logger;

        public BankCoSecurityCodeController(ILogger<BankCoSecurityCodeController> logger,
                                      IGenerateAndSendBusiness bankColombiaSecurityCodeGenerateAndSendBusiness,
                                      IValidateBusiness bankColombiaSecurityCodeValidateBusiness,
                                      IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _bankColombiaSecurityCodeGenerateAndSendBusiness = bankColombiaSecurityCodeGenerateAndSendBusiness;
            _controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
            _bankColombiaSecurityCodeValidateBusiness = bankColombiaSecurityCodeValidateBusiness;
        }


        /// <summary>
        /// Retorna código OTP
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>

        [HttpPost(Name = "GenerateAndSend")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoSecurityCodeGenerateAndSendResponse))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> GenerateAndSendAsync([FromBody] SecurityCodeGenerateAndSendRequestDto model)
        {
            var firmwareMobil = Request.Headers["Firmware"];
            if (string.IsNullOrEmpty(firmwareMobil))
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El firmwareMobile no puede ser nulo", false));

            model.firmwareMobil = firmwareMobil;

            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var response = await _bankColombiaSecurityCodeGenerateAndSendBusiness.GenerateAndSendAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/CIPrepareTransactionBusinessAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }


        /// <summary>
        /// Valida código OTP
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "Validate")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoSecurityCodeValidateResponse))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> ValidateAsync([FromBody] SecurityCodeValidateRequestDto model)
        {
            var firmwareMobil = Request.Headers["Firmware"];
            if (string.IsNullOrEmpty(firmwareMobil))
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El firmwareMobile no puede ser nulo", false));

            model.firmwareMobil = firmwareMobil;

            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var response = await _bankColombiaSecurityCodeValidateBusiness.ValidateAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/CIPrepareTransactionBusinessAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }
    }
}
