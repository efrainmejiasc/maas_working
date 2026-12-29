using System.Net;
using Microsoft.AspNetCore.Mvc;
using Vettica.Maas.App.BankCo.Api.Attributes;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Common.Application;
using Vettica.Maas.App.BankCo.Common.Utilities;
using Vettica.Maas.App.BankCo.Constants;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.Application.Response;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Api.Controllers
{
    /// <summary>
    /// ESTE CONTROLADOR Y SUS METODOS VAN CONTRA API BANCOLOMBIA  -- BankCoCashInController
    /// </summary>
    /// 

    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BankCoCashInController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly IBankColombiaCIPrepareTransactionBusiness _bankColombiaCIPrepareTransactionBusiness;
        private readonly ILogger<BankCoCashInController> _logger;
        private readonly IBankColombiaCIRetrieveTermsBusiness _bankColombiaCIRetrieveTermsBusiness;
        private readonly IBankColombiaCIRetrieveStatusBusiness _bankColombiaCIRetrieveStatusBusiness;
        private readonly IBankColombiaMaxAmountCashInDaily _bankColombiaMaxAmountCashInDaily;


        public BankCoCashInController(ILogger<BankCoCashInController> logger,
                                      IBankColombiaCIPrepareTransactionBusiness bankColombiaCIPrepareTransactionBusiness,
                                      IBankColombiaCIRetrieveTermsBusiness bankColombiaCIRetrieveTermsBusiness,
                                      IBankColombiaCIRetrieveStatusBusiness bankColombiaCIRetrieveStatusBusiness,
                                      IBankColombiaMaxAmountCashInDaily bankColombiaMaxAmountCashInDaily,
                                      IHttpContextAccessor httpContextAccessor)
        {
            this._logger = logger;
            this._bankColombiaCIPrepareTransactionBusiness = bankColombiaCIPrepareTransactionBusiness;
            this._bankColombiaCIRetrieveTermsBusiness = bankColombiaCIRetrieveTermsBusiness;
            this._bankColombiaCIRetrieveStatusBusiness = bankColombiaCIRetrieveStatusBusiness;
            this._bankColombiaMaxAmountCashInDaily = bankColombiaMaxAmountCashInDaily;
            this._controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }


        /// <summary>
        /// Paso 1: Devuelve terminos de CashIn
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost(Name = "CIRetrieveTermsBusinessAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoCIRetrieveTermsResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(BankCoCIRetrieveTermsResponseDto))]

        public async Task<ActionResult> CIRetrieveTermsBusinessAsync([FromBody] CIRetrieveTermsRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                //var validateMaxCashInDaily = await this._bankColombiaMaxAmountCashInDaily.ValidateMaxAmountCashInDaily(model.data.customer.identification.relationshipId);
                //if (validateMaxCashInDaily)
                //{
                //    var restriction = new BankCoCIRetrieveTermsResponseDto()
                //    {
                //        responseCode = 422,
                //        httpCode = "422",
                //        httpMessage = "El usuario excede la restriccion de monto para CashIn"
                //    };

                //    return StatusCode(500, restriction);
                //}
             

                var response = await this._bankColombiaCIRetrieveTermsBusiness.CIRetrieveTermsBusinessAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/ CIRetrieveTermsBusinessAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }


        /// <summary>
        /// Paso 2: Prepara transaccion par el CashIN
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [RequireHeader(AppConstants.CognitoUserIdHeaderName)]
        [HttpPost(Name = "CIPrepareTransactionBusinessAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoCIPrepareTransactionResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(BankCoCIPrepareTransactionResponseDto))]
        public async Task<ActionResult> CIPrepareTransactionBusinessAsync([FromBody] CIPrepareTransactionRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            //if(model.data.operation.amount > Variable.MaxAmoutCashIn)
            //{
            //    var restriction = new BankCoCIPrepareTransactionResponseDto()
            //    {
            //        responseCode = 422,
            //        httpCode = "422",
            //        httpMessage = "La transaccion excede el monto de la restriccion por transaccion"
            //    };

            //    return StatusCode(500, restriction);
            //}

            try
            {
                var objValidacion = ValidateModelsConditions.ValidationsPrepareTransaction(model);
                if (objValidacion != "OK")
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(400, objValidacion, false));

                var response = await this._bankColombiaCIPrepareTransactionBusiness.CIPrepareTransactionBusinessAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 002 - Path: {_controllerName}/CIPrepareTransactionBusinessAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }


        /// <summary>
        ///  Paso 3: Devuelve estado de la operacion
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns
     
        [HttpPost(Name = "CIRetrieveStatusTransactionBusinessAsync")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoCIRetrieveStatusTransactionResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> CIRetrieveStatusTransactionBusinessAsync([FromBody] CIRetrieveStatusTransactionRequestDto model)
        {
            if (model == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(400, "El modelo no puede ser nulo", false));

            try
            {
                var response = await this._bankColombiaCIRetrieveStatusBusiness.CIRetrieveStatusTransactionBusinessAsync(model);
                if (response.responseCode >= 200 && response.responseCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(SetGenericResponse.SetGenericResponseDto(response.responseCode, "Error en la solicitud", false, response.httpCode, response.httpMessage, response.moreInformation));
            }
            catch (Exception ex)
            {
                this._logger.LogError($"\n\n ERROR 003 - Path: {_controllerName}/CIRetrieveStatusTransactionBusinessAsync, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }

    }
}
