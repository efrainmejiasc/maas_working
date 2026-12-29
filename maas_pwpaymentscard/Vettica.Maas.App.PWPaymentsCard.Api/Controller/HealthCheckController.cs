using Microsoft.AspNetCore.Mvc;
using System.Net;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;

namespace Vettica.Maas.App.PWPaymentsCard.Api.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class HealthCheckController : ControllerBase
    {
        private readonly IAwsKmsBusiness _awsKmsBusiness;
        private readonly ILogger<HealthCheckController> _logger;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;
        public HealthCheckController(ILogger<HealthCheckController> logger,
                                     IAwsKmsBusiness awsKmsBusiness,
                                     IAppCryptographySecurityBussiness appCryptographySecurityBussiness)
        {
            this._logger = logger;
            this._awsKmsBusiness = awsKmsBusiness;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
        }

        [HttpGet]
        public async Task<ActionResult> Check()
        {
            return await Task<OkResult>.Run(() =>
            {
                return Ok();
            });
        }

        /// <summary>
        /// Prueba para Encripta un Objeto .
        /// </summary>
        /// <param name="model">objeto clase para ser encriptada</param>
        /// <returns>Informacion encriptada</returns>

        [HttpPost(Name = "EncryptedDataRSA")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(string))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(string))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(string))]
        public async Task<ActionResult> EncryptedDataRSAAsync([FromBody] object model)
        {
            try
            {
                var encryptedData = await this._awsKmsBusiness.EncryptedDataFromJson(model.ToString(), 1);
                return Ok(encryptedData);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error converting object to string: {ex.Message}");
            }
        }


        /// <summary>
        /// Prueba para Encripta texto.
        /// </summary>
        /// <param name="textPlain">Texto para encriptar</param>
        /// <returns>Informacion encriptada</returns>

        [HttpGet(Name = "EncryptedDataAES")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(string))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(string))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(string))]
        public ActionResult EncryptedDataAESAsync(string textPlain)
        {
            try
            {
                var encryptedData = this._appCryptographySecurityBussiness.Encrypted(textPlain);
                var decryptedData = this._appCryptographySecurityBussiness.Decrypted(encryptedData);
                var strData = ($"Texto Plano: " + decryptedData + " " + "Texto Codificado: " + encryptedData);
                return Ok(strData);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error converting object to string: {ex.Message}");
            }
        }
    }
}
