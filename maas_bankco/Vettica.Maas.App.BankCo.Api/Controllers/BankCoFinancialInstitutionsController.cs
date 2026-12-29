using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Common.Utilities;
using Vettica.Maas.App.BankCo.Dtos.Application.Response;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BankCoFinancialInstitutionsController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly IBankColombiaFinancialInstitutionBusiness _bankCoFinancialInstitutionBusiness;
        private readonly ILogger<BankCoFinancialInstitutionsController> _logger;

        public BankCoFinancialInstitutionsController(ILogger<BankCoFinancialInstitutionsController> logger,
                                                     IBankColombiaFinancialInstitutionBusiness bankCoFinancialInstitutionBusiness,
                                                     IHttpContextAccessor httpContextAccessor)
        {
            this._logger = logger;
            this._bankCoFinancialInstitutionBusiness = bankCoFinancialInstitutionBusiness;
            this._controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }

        /// <summary>
        ///  Retorna lista de instituciones financieras 
        /// </summary>
        /// <returns></returns>

        [HttpGet("{ip}", Name = "RetrieveFinancialInstitutionsAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoFinancialInstitutionsResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> RetrieveFinancialInstitutionsAsync(string ip)
        {
            var firmwareMobile = Request.Headers["Firmware"];
            if (string.IsNullOrEmpty(firmwareMobile))
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "Error en la solicitud", false, "400", "El firmwareMobil no puede ser vacio", "El firmwareMobil no puede ser vacio"));
            else if (string.IsNullOrEmpty(ip))
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "Error en la solicitud", false, "400", "El ip no puede ser vacio", "El ip no puede ser vacio"));

            try
            {
                var response = await this._bankCoFinancialInstitutionBusiness.RetrieveFinancialInstitutionsAsync(firmwareMobile, ip);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/ RetrieveFinancialInstitutionsAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }


    }
}
