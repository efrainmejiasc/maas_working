using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Common.Utilities;
using Vettica.Maas.App.BankCo.Dtos.Application.Response;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Api.Controllers
{
    /// <summary>
    /// ESTE CONTROLADOR Y SUS METODOS VAN CONTRA API BANCOLOMBIA  -- BankCoCashOutController 
    /// </summary>
    /// 

    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BankCoCashOutController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly IBankColombiaCashOutBusiness _bankColombiaCashOutBusiness;
        private readonly ILogger<BankCoCashOutController> _logger;

        public BankCoCashOutController(ILogger<BankCoCashOutController> logger,
                                      IBankColombiaCashOutBusiness bankColombiaCashOutBusiness,
                                      IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _bankColombiaCashOutBusiness = bankColombiaCashOutBusiness;
            _controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }


        /// <summary>
        /// Retorna código de cash out
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "GenerateCode")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoCOGenerateCodeResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> GenerateCodeAsync([FromBody] BankCoCOGenerateCodeRequestDto model)
        {
            var firmwareMobile = Request.Headers["Firmware"];
            if (string.IsNullOrEmpty(firmwareMobile))
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El firmwareMobile no puede ser nulo", false));

            model.firmwareMobile = firmwareMobile;

            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var response = await _bankColombiaCashOutBusiness.CashOutBusinessAsync(model);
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
