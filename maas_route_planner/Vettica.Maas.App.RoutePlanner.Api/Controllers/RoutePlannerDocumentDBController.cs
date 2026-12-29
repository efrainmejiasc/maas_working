using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Configuration;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Vettica.Maas.App.RoutePlanner.Business.Business;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Common.Application;
using Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass;
using Vettica.Maas.App.RoutePlanner.DataDocumentalModel.IRepositories;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Policy = "CustomerPolicy")]
    public class RoutePlannerDocumentDBController : ControllerBase 
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<RoutePlannerDocumentDBController> _logger;
        private readonly IRegisterManualDocumentDBBusiness _registerManualDocumentBusiness;
        private readonly ConnectionStrings _connectionStringSettings;

        public RoutePlannerDocumentDBController(ILogger<RoutePlannerDocumentDBController> logger,
                                                  IHttpContextAccessor httpContextAccessor,
                                                  IRegisterManualDocumentDBBusiness registerManualDocumentDBBusiness,
                                                  ConnectionStrings connectionStrings) 
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _connectionStringSettings = connectionStrings;
            _registerManualDocumentBusiness = registerManualDocumentDBBusiness;
        }

        /// <summary>
        /// Registar de forma manual en la DocumentDB
        /// </summary>        
        /// <returns> Retorna un ok en creacion del registro</returns>
        [HttpPost(Name = "RegisterManualDocumentDB")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RegisterManualResponse))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RegisterManualResponse))]
        public async Task<ActionResult> RegisterManualDocumentDBAsync(RegisterDocumentDBRequestDto registerDocumentDBRequestDto)
        {
            const string context = "RoutePlannerDocumentDBController/RegisterManualDocumentDBAsync";
            if (string.IsNullOrEmpty(registerDocumentDBRequestDto.CognitoUserId))
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RegisterManualResponse(), false, 400, "El cognitoUserId no puede ser nulo o vacio"));

            try
            {
                var response = await _registerManualDocumentBusiness.RegisterManualDocumentDBAsync(registerDocumentDBRequestDto);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                {
                    _logger.ApiLog(response.httpCode, context, "Business Logic Error", response);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.ApiLog(500, context, "ERROR 001: Unhandled Exception", registerDocumentDBRequestDto, ex);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RegisterManualResponse(), false, 500, ex.Message));
            }
        }

        /// <summary>
        /// Registar de forma manual en la DocumentDB
        /// </summary>
        /// <param name="CognitoUserId">El identificador del usuario Cognito.</param>
        /// <returns> Retorna un ok en creacion del registro</returns>
        [HttpPost(Name = "GetManualDocumentDB")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(RegisterManualResponse))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.BadRequest, Type = typeof(RegisterManualResponse))]
        public async Task<ActionResult>GetManualDocumentDBAsync(string CognitoUserId)
        {
            const string context = "RoutePlannerDocumentDBController/GetManualDocumentDBAsync";
            if (string.IsNullOrEmpty(CognitoUserId))
                return BadRequest(SetCommonPropertyResponse.SetClassResponse(new RegisterManualResponse(), false, 400, "El cognitoUserId no puede ser nulo o vacio"));

            try
            {
                var response = await _registerManualDocumentBusiness.GetManualDocumentDBAsync(CognitoUserId);
                if (response.httpCode >= 200 && response.httpCode <= 299)
                    return Ok(response);
                else
                {
                    _logger.ApiLog(response.httpCode, context, "Business Logic Error", response);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.ApiLog(500, context, "ERROR 002: Unhandled Exception", new { cognitoUserId = CognitoUserId }, ex);
                return StatusCode(500, SetCommonPropertyResponse.SetClassResponse(new RegisterManualResponse(), false, 500, ex.Message));
            }
        }


        /// <summary>
        /// Prueba de conexión a DocumentDB
        /// </summary>
        /// <returns>Mensaje de éxito o fallo en la conexión</returns>
        [HttpGet(Name = "TestDocumentDBConnection")]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.OK, Type = typeof(string))]
        [ProducesResponseType(statusCode: (int)HttpStatusCode.InternalServerError, Type = typeof(string))]
        public ActionResult TestDocumentDBConnection()
        {
            const string context = "RoutePlannerDocumentDBController/TestDocumentDBConnection";
            try
            {
                string connectionString = "REDACTED"; // Agrega la cadena de conexión a DocumentDB aquí
                var certificatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", _connectionStringSettings.TlsCertificatePath);

                if (!System.IO.File.Exists(certificatePath))
                {
                    throw new FileNotFoundException($"No se encontró el certificado en la ruta: {certificatePath}");
                }

                var certificate = new X509Certificate2(certificatePath);

                var settings = MongoClientSettings.FromConnectionString(connectionString);
                //settings.SslSettings = new SslSettings
                //{
                //    ClientCertificates = new[] { certificate },
                //    ServerCertificateValidationCallback = (sender, cert, chain, sslPolicyErrors) =>
                //    {
                //        if (sslPolicyErrors == System.Net.Security.SslPolicyErrors.None)
                //            return true;

                //        return false;
                //    }
                //};
                settings.SslSettings = new SslSettings
                {
                    ClientCertificates = new[] { certificate },
                    EnabledSslProtocols = System.Security.Authentication.SslProtocols.Tls12,
                    ServerCertificateValidationCallback = (sender, cert, chain, sslPolicyErrors) =>
                    {
                        // Validación estricta en producción
                        return sslPolicyErrors == System.Net.Security.SslPolicyErrors.None;
                    }
                };

                var client = new MongoClient(settings);

                var database = client.GetDatabase("admin");

                var command = new BsonDocument { { "ping", 1 } };
                database.RunCommand<BsonDocument>(command);

                return Ok("Conexión exitosa a DocumentDB");
            }
            catch (Exception ex)
            {
                _logger.ApiLog(500, context, "ERROR 003: Unhandled Exception", new { }, ex);
                return StatusCode(500, $"Error al conectar con DocumentDB: {ex.Message}");
            }
        }
    }
}
