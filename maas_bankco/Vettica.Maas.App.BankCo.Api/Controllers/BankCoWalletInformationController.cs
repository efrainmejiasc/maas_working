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
    /// ESTE CONTROLADOR Y SUS METODOS VAN CONTRA API BANCOLOMBIA  -- BankCoWalletInformationController  saldo de la Billetera
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BankCoWalletInformationController : ControllerBase
    {
        #region INICIALIZACION

        private readonly string _controllerName;
        private readonly IBankColombiaWalletInformationBusiness _bankColombiaWalletInformationBusiness;
        private readonly ILogger<BankCoWalletInformationController> _logger;

        public BankCoWalletInformationController(ILogger<BankCoWalletInformationController> logger,
                                                 IBankColombiaWalletInformationBusiness bankColombiaWalletInformationBusiness,
                                                 IHttpContextAccessor httpContextAccessor)
        {
            this._logger = logger;
            this._bankColombiaWalletInformationBusiness = bankColombiaWalletInformationBusiness;
            this._controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }

        #endregion

        /// <summary>
        /// Devuelve el saldo de la billetera
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>

        [HttpPost(Name = "WalletInformationBalanceAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoWalletInformationResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> WalletInformationBalanceAsync([FromBody] WalletInformationRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var response = await this._bankColombiaWalletInformationBusiness.WalletInformationBalanceAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/WalletInformationBalanceAsync \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }
    }
}
