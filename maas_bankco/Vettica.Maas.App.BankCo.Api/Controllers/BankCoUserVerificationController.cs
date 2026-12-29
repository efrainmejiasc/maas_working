using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;
using Vettica.Maas.App.BankCo.Business.Business;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Common.Application;
using Vettica.Maas.App.BankCo.Common.Utilities;
using Vettica.Maas.App.BankCo.Constants.Enums;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.Application.Response;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response.UserWallet;

namespace Vettica.Maas.App.BankCo.Api.Controllers
{
    /// <summary>
    /// ESTE CONTROLADOR Y SUS METODOS VAN CONTRA API BANCOLOMBIA  -- BankCoUserVerificationController  Verificacion de usuario vs Bancolombia
    /// </summary>

    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BankCoUserVerificationController : ControllerBase
    {
        #region INICIALIZACION

        private readonly string _controllerName;
        private readonly ILogger<BankCoUserVerificationController> _logger;
        private readonly IBankColombiaUserVerificationBusiness _bankColombiaUserVerificationBusiness;
        private readonly IBankColombiaUserDeleteBusiness _bankColombiaUserDeleteBusiness;
        private readonly IBankColombiaMaxAlmNumber _bankColombiaMaxAlmNumber;
        private readonly IBankColombiaRSIAuthBusiness _bankColombiaRSIAuthBusiness;
        private readonly IBankColombiaRSIRenewBusiness _bankColombiaRSIRenewBusiness;

        public BankCoUserVerificationController(ILogger<BankCoUserVerificationController> logger,
                                                IBankColombiaUserVerificationBusiness bankColombiaUserVerificationBusiness,
                                                IBankColombiaUserDeleteBusiness bankColombiaUserDeleteBusiness,
                                                IBankColombiaMaxAlmNumber bankColombiaMaxAlmNumber,
                                                IHttpContextAccessor httpContextAccessor,
                                                IBankColombiaRSIAuthBusiness bankColombiaRSIAuthBusiness,
                                                IBankColombiaRSIRenewBusiness bankColombiaRSIRenewBusiness)
        {
            this._logger = logger;
            this._bankColombiaUserVerificationBusiness = bankColombiaUserVerificationBusiness;
            this._bankColombiaUserDeleteBusiness = bankColombiaUserDeleteBusiness;
            this._bankColombiaMaxAlmNumber = bankColombiaMaxAlmNumber;
            this._controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
            this._bankColombiaRSIAuthBusiness = bankColombiaRSIAuthBusiness;
            this._bankColombiaRSIRenewBusiness = bankColombiaRSIRenewBusiness;
        }

        #endregion



        /// <summary>
        /// Valida si el usuario aplica para sincronizacion del producto
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>

        [HttpPost(Name = "UserVerificationAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoWSCustomerValidateResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(BankCoSyncNotApply))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(BankCoWSCustomerValidateResponseDto))]
        public async Task<ActionResult> UserVerificationAsync([FromBody] WSCustomerVerificationRequestDto model)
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
                        httpMessage = "El firmware excede la restriccion para vinculacion ALM"
                    };

                    return StatusCode(500, restriction);
                }


                var objValidacion = ValidateModelsConditions.ValidateDocumentType(model.data.customer.identification.type);
                if (objValidacion != "OK")
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(400, objValidacion, false));

                var response = await this._bankColombiaUserVerificationBusiness.UserVerificationAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                {
                    var resultValid = JsonConvert.DeserializeObject<BankCoWSCustomerValidateResponseDto>(response.strResponse);
                    resultValid.responseCode = response.responseCode; 
                    return Ok(resultValid);
                }
                else if (response.responseCode == 404)
                {
                    var resultNotValid = JsonConvert.DeserializeObject<BankCoSyncNotApply>(response.strResponse);
                    var codeError = resultNotValid.errors[0].code;
                    if(codeError == ErrorEnum.ErrorCode.BP20272.ToString()) {
                        resultNotValid.responseCode = response.responseCode;
                        return NotFound(resultNotValid);
                    }

                    return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
                }
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));

            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/UserVerificationAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }


        /// <summary>
        /// Paso 1: Autenticacion de usuario para actualizacion del RelationShipId
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "UserRsiAuthenticationAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoRSIAuthResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> UserRsiAuthenticationAsync([FromBody] RSIAuthRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var response = await this._bankColombiaRSIAuthBusiness.RSIAuthenticationBusinessAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));

            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 002 - Path: {_controllerName}/UserRsiAutenticationAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return StatusCode(500,SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }


        /// <summary>
        /// Paso 2: Solicitud del nuevo RelationShipId y actualizacion en DB
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "UserRsiRenewAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoRSIRenewResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> UserRsiRenewAsync([FromBody] RSIRenewRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var response = await this._bankColombiaRSIRenewBusiness.RSIRenewBusinessAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 003 - Path: {_controllerName}/UserRsiRenewAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return StatusCode(500, SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }


        /// <summary>
        /// Eliminacion logica  de usuario
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>

        //[HttpPost(Name = "UserDeleteAsync")]
        //[ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(UserDeleteResponseDto))]
        //[ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        //public async Task<ActionResult> UserDeleteAsync([FromBody] UserDeleteRequestDto model)
        //{
        //    if (model == null)
        //        return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

        //    try
        //    {
        //        var reponse = await this._bankColombiaUserDeleteBusiness.UserDeleteBusinessAsync(model);
        //        return Ok(reponse);

        //    }
        //    catch (Exception ex)
        //    {
        //        this._logger.LogError($"\n\n ERROR 002 - Path: {_controllerName}/UserDeleteAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
        //        return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
        //    }
        //}


    }
}
