using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.BankCo.Api.Attributes;
using Vettica.Maas.App.BankCo.Business.Business.UserWallet;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Business.Interfaces.UserWallet;
using Vettica.Maas.App.BankCo.Common.Utilities;
using Vettica.Maas.App.BankCo.Constants;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.Application.Request.BankCoUserWallet;
using Vettica.Maas.App.BankCo.Dtos.Application.Response;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response.UserWallet;

namespace Vettica.Maas.App.BankCo.Api.Controllers
{
    /// <summary>
    /// ESTE CONTROLADOR Y SUS METODOS VAN SOLO CONTRA LA DB MAASPAY NO CONTRA API BANCOLOMBIA -- BankCoUserWalletController   
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class BankCoUserWalletController : ControllerBase
    {
        private readonly string _controllerName;
        private readonly ILogger<BankCoUserWalletController> _logger;
        IGetPhoneMaskedBusiness _getPhoneMaskedBusiness;
        IPostPhoneConfirmBusiness _postPhoneConfirmBusiness;
        IPostEventCounterBusiness _postEventCounterBusiness;
        IGetInformationBusiness _getInformationBusiness;
        IGetTermsConditionsBusiness _getTermsConditionsBusiness;

        public BankCoUserWalletController(ILogger<BankCoUserWalletController> logger,
                                            IGetPhoneMaskedBusiness getPhoneMaskedBusiness,
                                            IPostPhoneConfirmBusiness postPhoneConfirmBusiness,
                                            IGetInformationBusiness getInformationBusiness,
                                            IPostEventCounterBusiness postEventCounterBusiness,
                                            IGetTermsConditionsBusiness getTermsConditionsBusiness,
                                            IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _getPhoneMaskedBusiness = getPhoneMaskedBusiness;
            _postPhoneConfirmBusiness = postPhoneConfirmBusiness;
            _getInformationBusiness = getInformationBusiness;
            _postEventCounterBusiness = postEventCounterBusiness;
            _getTermsConditionsBusiness = getTermsConditionsBusiness;
            _controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
        }

        [HttpGet]
        [RequireHeader(AppConstants.CognitoUserIdHeaderName)]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(GetInformationUserWalletResponse))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> Get([FromQuery] GetUserWalletInformationQueryRequest getUserWalletInformationQueryRequest)
        {
            try
            {
                var result = await _getInformationBusiness.ObtenerInformationAsync(getUserWalletInformationQueryRequest.Firmware, getUserWalletInformationQueryRequest.Email, CancellationToken.None);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/{nameof(Get)}, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }

        [HttpGet("[action]")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankCoTermsConditionsResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> TermsConditionsBankCo([FromQuery] GetTermsConditionsQueryRequest getTermsConditionsQueryRequest)
        {
            try
            {
                var result = await _getTermsConditionsBusiness.GetTermsConditionsBusinessAsync(getTermsConditionsQueryRequest.Firmware, getTermsConditionsQueryRequest.Email, getTermsConditionsQueryRequest.Ip, CancellationToken.None);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/{nameof(Get)}, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }

        [HttpGet("[action]")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(GetPhoneMaskedResponse))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> PhoneMasked([FromQuery] GetPhoneMaskedBankCoUserWalletRequest request)
        {
            if (request == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, "El modelo no puede ser nulo", false));

            var result = await _getPhoneMaskedBusiness.ObtenerPhoneUserWalletByDocumentAsync(request.DocumentType, request.DocumentNumber, CancellationToken.None);
            return Ok(result);

        }

        [HttpPost("[action]")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(GenericResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> PhoneConfirm([FromBody] PostPhoneConfirmBankCoUserWalletRequest request)
        {
            if (request == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, "El modelo no puede ser nulo", false));

            try
            {
                await _postPhoneConfirmBusiness.ValidarPhoneUserWalletByDocumentAsync(request.DocumentType, request.DocumentNumber, request.PhoneNumber, CancellationToken.None);
                return Ok(SetGenericResponse.SetGenericResponseDto(200, "PhoneNumber valid", true, "200", "PhoneNumber valid"));
            }
            catch (Exception ex)
            {
                _logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/{nameof(PhoneMasked)}, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }

        [HttpPost("[action]")]
        [RequireHeader(AppConstants.CognitoUserIdHeaderName)]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(PostEventCounterResponse))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(GenericResponseDto))]
        public async Task<ActionResult> EventCounter([FromBody] PostEventCounterRequest request)
        {
            if (request == null)
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, "El modelo no puede ser nulo", false));

            try
            {
                var response = await _postEventCounterBusiness.EventCounter(request.EventName, CancellationToken.None);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"\n\n ERROR 001 - Path: {_controllerName}/{nameof(EventCounter)}, \n StackTrace: {ex.StackTrace}, \n ErrorMensaje: {ex.Message}");
                return BadRequest(SetGenericResponse.SetGenericResponseDto(500, ex.Message, false));
            }
        }
    }
}
