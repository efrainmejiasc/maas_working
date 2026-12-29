using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Common.Application;
using Vettica.Maas.App.BankCo.Common.Utilities;
using Vettica.Maas.App.BankCo.Dtos.Application.Response;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Api.Controllers
{
    /// <summary>
    ///  Creacion de productos Bancolombia
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BankCoProductsManagementController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly ILogger<BankCoProductsManagementController> _logger;
        private readonly IBankColombiaAcceptTermsBusiness _bankColombiaAcceptTermsBusiness;
        private readonly IBankColombiaValidateOtpBusiness _bankColombiaValidateOtpBusiness;
        private readonly IBankColombiaCreateProductBusiness _bankColombiaCreateProductBusiness;
        private readonly IBankColombiaGetTermsConditionsBusiness _bankColombiaGetTermsConditionsBusiness;
        public BankCoProductsManagementController(ILogger<BankCoProductsManagementController> logger,
                                                  IBankColombiaAcceptTermsBusiness bankColombiaAcceptTermsBusiness,
                                                  IBankColombiaGetTermsConditionsBusiness bankColombiaGetTermsConditionsBusiness,
                                                  IBankColombiaValidateOtpBusiness bankColombiaValidateOtpBusiness,
                                                  IBankColombiaCreateProductBusiness bankColombiaCreateProductBusiness,
                                                  IHttpContextAccessor httpContextAccessor)
        {
            this._logger = logger;
            this._bankColombiaAcceptTermsBusiness = bankColombiaAcceptTermsBusiness;
            this._bankColombiaGetTermsConditionsBusiness = bankColombiaGetTermsConditionsBusiness;
            this._bankColombiaValidateOtpBusiness = bankColombiaValidateOtpBusiness;
            this._bankColombiaCreateProductBusiness = bankColombiaCreateProductBusiness;
            this._controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }
        /// <summary>
        /// Paso 1:  Retorna url y datos de terminos y condiciones
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>

        [HttpPost(Name = "GetTermsConditionsAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoTermsConditionsResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> GetTermsConditionsAsync([FromBody] CustomerTermsRequestDto model)
        {
            if (model == null) 
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400,"El modelo no puede ser nulo",false));

            try
            {
                var response = await this._bankColombiaGetTermsConditionsBusiness.GetTermsConditionsBusinessAsync(model);
                if(response.responseCode >= 200 &&  response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false,response.httpCode,response.httpMessage,response.moreInformation ));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/GetTermsConditionsAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }


        /// <summary>
        /// Paso 2: Aceptacion de terminos y condiciones por parte del usuario
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "AcceptTermsConditionsAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoAcceptTermsResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> AcceptTermsConditionsAsync([FromBody] AcceptTermsRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var objValidacion = ValidateModelsConditions.ValidationsAcceptTermsConditions(model);
                if ( objValidacion != "OK")
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(400, objValidacion, false));

                var response = await this._bankColombiaAcceptTermsBusiness.AcceptTermsConditionsBusinessAsync(model);

                return Ok(response);
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 002 - Path: {_controllerName}/AcceptTermsConditionsAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }

        /// <summary>
        /// Paso 3: Validacion de codigo OTP
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "ValidateOtpCodeAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoValidateOtpResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> ValidateOtpCodeAsync([FromBody] ValidateOtpRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var response = await this._bankColombiaValidateOtpBusiness.ValidateOtpCodeAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 003 - Path: {_controllerName}/ValidateOtpCodeAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }


        /// <summary>
        /// Paso 4: Creacion del producto Bancolombia
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "CreateProductAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoCreateProductResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> CreateProductAsync([FromBody] CreateProductRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var response = await this._bankColombiaCreateProductBusiness.CreateProductBusinessAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 004 - Path: {_controllerName}/CreateProductAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }
    }
}
