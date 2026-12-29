using Microsoft.AspNetCore.Mvc;
using System.Net;
using Microsoft.Extensions.Caching.Memory;
using Vettica.Maas.App.PsePayments.Core.DTOs.Request;
using Vettica.Maas.App.PsePayments.Core.DTOs.Response;
using Vettica.Maas.App.PsePayments.Core.Interfaces;

namespace Vettica.Maas.App.PsePayments.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PsePaymentsController : ControllerBase
    {
        private readonly ILogger<PsePaymentsController> _logger;
        private readonly IPWListBankBusiness _pWListBankBusiness;
        private readonly IMemoryCache _cache;
        private readonly string _controllerName;
        private readonly IPWCreatePurchasePseBusiness _pWCreatePurchasePseBusiness;
        private readonly IPWCreatePaymentPseBusiness _pWCreatePaymentPseBusiness;

        private const string BANK_LIST_CACHE_KEY = "BankList_PSE";
        private const int CACHE_DURATION_HOURS = 24; // Ajusta según necesidad

        public PsePaymentsController(ILogger<PsePaymentsController> logger,
            IPWListBankBusiness pWListBankBusiness,
            IHttpContextAccessor httpContextAccessor,
            IPWCreatePurchasePseBusiness pWCreatePurchasePseBusiness,
            IPWCreatePaymentPseBusiness pWCreatePaymentPseBusiness,
            IMemoryCache cache)
        {
            _logger = logger;
            _pWListBankBusiness = pWListBankBusiness;
            _cache = cache;
            _controllerName = httpContextAccessor.HttpContext.Request.RouteValues["controller"].ToString();
            _pWCreatePurchasePseBusiness = pWCreatePurchasePseBusiness;
            _pWCreatePaymentPseBusiness = pWCreatePaymentPseBusiness;
        }

        /// <summary>
        /// Función de controlador para obtener listado de bancos.
        /// </summary>
        /// <remarks>
        /// La lista se cachea por 24 horas para reducir llamadas al proveedor.
        /// </remarks>
        /// <returns>Se devuelve un listado de bancos desde PaymentsWay para escoger con cual realizar el pago.</returns>
        [HttpGet(Name = "BankList")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(BankListResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(BankListResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(BankListResponseDto))]
        public async Task<ActionResult> GetBankListPSEAsync()
        {
            try
            {
                // Intentar obtener del cache
                if (_cache.TryGetValue(BANK_LIST_CACHE_KEY, out BankListResponseDto cachedResponse))
                {
                    _logger.LogInformation("Lista de bancos obtenida del cache");
                    return Ok(cachedResponse);
                }

                // Si no está en cache, obtener del servicio
                _logger.LogInformation("Lista de bancos no encontrada en cache, consultando servicio");
                var response = await _pWListBankBusiness.GetBankListAsync();

                if (response.httpCode >= 200 && response.httpCode <= 299)
                {
                    // Guardar en cache solo si la respuesta es exitosa
                    var cacheOptions = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(CACHE_DURATION_HOURS),
                        Priority = CacheItemPriority.Normal
                    };

                    _cache.Set(BANK_LIST_CACHE_KEY, response, cacheOptions);
                    _logger.LogInformation("Lista de bancos guardada en cache por {Hours} horas", CACHE_DURATION_HOURS);

                    return Ok(response);
                }

                return StatusCode(response.httpCode, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERROR 001 - Path: {Controller}/{Action}", nameof(PsePaymentsController), nameof(GetBankListPSEAsync));

                return StatusCode(StatusCodes.Status500InternalServerError, new BankListResponseDto
                {
                    httpCode = StatusCodes.Status500InternalServerError,
                    httpMessage = "Ocurrió un error inesperado al obtener la lista de bancos.",
                    Bancos = new List<BancoDto>(),
                    statusRequest = false
                });
            }
        }

        /// <summary>
        /// Función de controlador para crear la compra.
        /// </summary>
        /// <remarks>
        /// Ejemplo de request:
        ///
        ///     POST /CreatePurchasePse
        ///     {
        ///        "CardNumber": "1010000008582736",
        ///        "Names": "Pepito",
        ///        "LastNames": "Perez",
        ///        "IdentificationTypeId": 1,
        ///        "Phone": "315456894",
        ///        "Email": "pepito.perez@moovia.co",
        ///        "Address": "Carrera 7 24-89",
        ///        "RechargeAmount": 10100,
        ///        "CostAmount": 100,
        ///        "IvaAmount": 0,
        ///        "IdentificationNumber": "25716146",
        ///        "CustomerIp": "201.244.156.175",
        ///        "ClientId": 4,
        ///        "CognitoUserId": "38571f81-2990-2y56-a6a5-27593036c84a"
        ///      }
        /// </remarks>
        /// <param name="model">Datos de la persona</param>
        /// <returns>Se devuelve un payments id que se utilizara para crear el pago de PSE</returns>
        [HttpPost(Name = "CreatePurchasePse")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CreatePurchasePseResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CreatePurchasePseResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(CreatePurchasePseResponseDto))]
        public async Task<ActionResult> CreatePurchasePseAsync(CreatePurchasePseRequestDto model)
        {
            try
            {
                var response = await _pWCreatePurchasePseBusiness.CreatePurchasePseAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERROR 002 - Path: {Controller}/{Action}", nameof(PsePaymentsController), nameof(CreatePurchasePseAsync));

                // Devolvemos un error consistente con el contrato
                return StatusCode(StatusCodes.Status500InternalServerError, new CreatePurchasePseResponseDto
                {
                    httpCode = StatusCodes.Status500InternalServerError,
                    httpMessage = "Ocurrió un error inesperado al crear la comprar.",
                    statusRequest = false
                });
            }
        }

        /// <summary>
        /// Función de controlador para crear el pago hacia Payments.
        /// </summary>
        /// <remarks>
        /// Ejemplo de request:
        ///
        ///     POST /CreatePaymentPse
        ///     {
        ///        "Payment_id": "1010000008582736202509024885",
        ///        "AchBankCode": "1022",
        ///        "BankName": "BANCO UNION COLOMBIANO"
        ///      }
        /// </remarks>
        /// <param name="model">informacion del banco seleccionado</param>
        /// <returns>Se devuelve la URL de la pasarela de pagos</returns>
        [HttpPost(Name = "CreatePaymentPse")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(CreatePaymentPseResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(CreatePaymentPseResponseDto))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.NotFound, Type = typeof(CreatePaymentPseResponseDto))]
        public async Task<ActionResult> CreatePaymentPseAsync(CreatePaymentPseRequestDto model)
        {
            try
            {
                var response = await _pWCreatePaymentPseBusiness.CreatePaymentPseAsync(model);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERROR 002 - Path: {Controller}/{Action}", nameof(PsePaymentsController), nameof(CreatePaymentPseAsync));

                // Devolvemos un error consistente con el contrato
                return StatusCode(StatusCodes.Status500InternalServerError, new CreatePaymentPseResponseDto
                {
                    httpCode = StatusCodes.Status500InternalServerError,
                    httpMessage = "Ocurrió un error inesperado al crear el pago.",
                    statusRequest = false
                });
            }
        }


    }
}
