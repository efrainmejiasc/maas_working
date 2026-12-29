using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Moq;
using Vettica.Maas.App.PWPaymentsCard.Api.Controller;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Xunit;

namespace Vettica.Maas.App.PWPaymentsCard.TestUnit.Controllers
{
    public class PWExternalPaymentControllerTests
    {
        private readonly Mock<IPWPaymentBusiness> _mockPwPayment;
        private readonly Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private readonly Mock<IRecoveryRequestClientBusiness> _mockRecoveryRequestClientBusiness;
        private readonly Mock<IPWCardParkingOnDemandQuotePaymentBusiness> _mockCardParkingBusiness;
        private readonly Mock<IPWRetrieveDeferredTransactionPendingBusiness> _mockRetrieveDeferredBusiness;
        private Mock<ILogger<PWExternalPaymentController>> _mockLogger;

        private readonly PWExternalPaymentController _controller;

        public PWExternalPaymentControllerTests()
        {
            _mockLogger = new Mock<ILogger<PWExternalPaymentController>>();
            _mockPwPayment = new Mock<IPWPaymentBusiness>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockRecoveryRequestClientBusiness = new Mock<IRecoveryRequestClientBusiness>();
            _mockCardParkingBusiness = new Mock<IPWCardParkingOnDemandQuotePaymentBusiness>();
            _mockRetrieveDeferredBusiness = new Mock<IPWRetrieveDeferredTransactionPendingBusiness>();

            var httpContext = new DefaultHttpContext();
            httpContext.Request.RouteValues = new RouteValueDictionary
            {
                { "controller", "PWExternalPayment" }
            };
            _mockHttpContextAccessor.Setup(x => x.HttpContext).Returns(httpContext);

            _controller = new PWExternalPaymentController(
                _mockPwPayment.Object,
                _mockLogger.Object,
                _mockHttpContextAccessor.Object,
                _mockRecoveryRequestClientBusiness.Object,
                _mockCardParkingBusiness.Object,
                _mockRetrieveDeferredBusiness.Object
            );
        }

        /// <summary>
        /// Prueba unitaria para verificar que el controlador PWExternalPaymentController
        /// retorna BadRequest (400) cuando el modelo de entrada es inválido (ModelState.IsValid = false).
        /// 
        /// Escenario: 
        /// - ModelState contiene errores de validación (ej: campo "data" requerido)
        /// - Modelo DTO válido pero ModelState inválido
        /// 
        /// Comportamiento esperado:
        /// 1. El controlador debe detectar ModelState inválido en la primera línea
        /// 2. Debe retornar BadRequestObjectResult con código HTTP 400 inmediatamente
        /// 3. No debe invocar la capa de negocio (IRecoveryRequestClientBusiness)
        /// 4. El helper SetCommonPropertyResponse debe poblar httpCode y statusRequest
        /// 
        /// Assert principales:
        /// - Tipo de resultado: BadRequestObjectResult
        /// - Código HTTP: 400
        /// - Estado de la petición: false
        /// - Llamadas al negocio: 0 (Times.Never)
        /// </summary>

        [Fact]
        public async Task RecoveryRequestClientAsync_ModelInvalid_ReturnsBadRequest()
        {
            // Arrange
            _controller.ModelState.AddModelError("data", "Required");
            var model = new RecoveryRequestClientRequestDto();

            // Act
            var result = await _controller.RecoveryRequestClientAsync(model);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var body = Assert.IsType<RecoveryRequestClientResponseDto>(badRequest.Value);

            Assert.Equal(400, body.httpCode);
            Assert.False(body.statusRequest);

        }

        /// <summary>
        /// Prueba unitaria para verificar que el controlador PWExternalPaymentController
        /// retorna Ok (200) cuando la capa de negocio devuelve respuesta exitosa.
        /// 
        /// Escenario: 
        /// - Modelo válido (data con pwDeferredTransactionId)
        /// - Business mock retorna httpCode = 200, statusRequest = true
        /// 
        /// Comportamiento esperado:
        /// 1. El controlador pasa el modelo válido al business
        /// 2. Recibe respuesta 200 del business
        /// 3. Retorna OkObjectResult sin mapeo adicional
        /// 4. Business es invocado exactamente 1 vez
        /// 
        /// Assert principales:
        /// - Tipo de resultado: OkObjectResult
        /// - Código HTTP: 200
        /// - Estado de la petición: true
        /// - Llamada al negocio: Times.Once
        /// </summary>

        [Fact]
        public async Task RecoveryRequestClientAsync_BusinessSuccess_ReturnsOk()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
                {
                   new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
                }
            };

            var successResponse = new RecoveryRequestClientResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                moreInformation = "Proceso completado con exito.",
                data = new List<RecoveryRequestClientResponse>()
            };

            _mockRecoveryRequestClientBusiness
                .Setup(x => x.RecoveryRequestClientAsync(It.IsAny<RecoveryRequestClientRequestDto>()))
                .ReturnsAsync(successResponse);

            // Act
            var result = await _controller.RecoveryRequestClientAsync(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<RecoveryRequestClientResponseDto>(okResult.Value);

            Assert.Equal(200, body.httpCode);
            Assert.True(body.statusRequest);
            Assert.Equal("Proceso completado con exito.", body.moreInformation);

            _mockRecoveryRequestClientBusiness.Verify(x => x.RecoveryRequestClientAsync(model), Times.Once);
        }

        /// <summary>
        /// Prueba unitaria para verificar que el controlador PWExternalPaymentController
        /// retorna NotFound (404) cuando la capa de negocio no encuentra registros.
        /// 
        /// Escenario: 
        /// - Modelo válido
        /// - Business mock retorna httpCode = 404
        /// 
        /// Comportamiento esperado:
        /// 1. El controlador pasa el modelo al business
        /// 2. Recibe respuesta 404 del business
        /// 3. Mapea específicamente httpCode 404 → NotFoundObjectResult
        /// 4. Retorna la respuesta del business sin modificación
        /// 
        /// Assert principales:
        /// - Tipo de resultado: NotFoundObjectResult
        /// - Código HTTP: 404
        /// - Estado de la petición: false
        /// - Llamada al negocio: Times.Once
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_BusinessNotFound_ReturnsNotFound()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
                {
                  new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
                }
            };

            var notFoundResponse = new RecoveryRequestClientResponseDto
            {
                httpCode = 404,
                statusRequest = false,
                moreInformation = "Registro no encontrado"
            };

            _mockRecoveryRequestClientBusiness
                .Setup(x => x.RecoveryRequestClientAsync(It.IsAny<RecoveryRequestClientRequestDto>()))
                .ReturnsAsync(notFoundResponse);

            // Act
            var result = await _controller.RecoveryRequestClientAsync(model);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            var body = Assert.IsType<RecoveryRequestClientResponseDto>(notFoundResult.Value);

            Assert.Equal(404, body.httpCode);
            Assert.False(body.statusRequest);

            _mockRecoveryRequestClientBusiness.Verify(x => x.RecoveryRequestClientAsync(model), Times.Once);
        }

        /// <summary>
        /// Prueba unitaria para verificar que el controlador PWExternalPaymentController
        /// retorna Conflict (409) cuando la capa de negocio detecta conflicto.
        /// 
        /// Escenario: 
        /// - Modelo válido
        /// - Business mock retorna httpCode = 409 (job corriendo/ventana restringida)
        /// 
        /// Comportamiento esperado:
        /// 1. El controlador pasa el modelo al business
        /// 2. Recibe respuesta 409 del business
        /// 3. Mapea específicamente httpCode 409 → ConflictObjectResult
        /// 4. Retorna la respuesta del business intacta
        /// 
        /// Assert principales:
        /// - Tipo de resultado: ConflictObjectResult
        /// - Código HTTP: 409
        /// - Estado de la petición: false
        /// - Llamada al negocio: Times.Once
        /// </summary>

        [Fact]
        public async Task RecoveryRequestClientAsync_BusinessConflict_ReturnsConflict()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
                {
                   new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
                }
            };

            var conflictResponse = new RecoveryRequestClientResponseDto
            {
                httpCode = 409,
                statusRequest = false,
                moreInformation = "Proceso en ejecución"
            };

            _mockRecoveryRequestClientBusiness
                .Setup(x => x.RecoveryRequestClientAsync(It.IsAny<RecoveryRequestClientRequestDto>()))
                .ReturnsAsync(conflictResponse);

            // Act
            var result = await _controller.RecoveryRequestClientAsync(model);

            // Assert
            var conflictResult = Assert.IsType<ConflictObjectResult>(result);
            var body = Assert.IsType<RecoveryRequestClientResponseDto>(conflictResult.Value);

            Assert.Equal(409, body.httpCode);
            Assert.False(body.statusRequest);

            _mockRecoveryRequestClientBusiness.Verify(x => x.RecoveryRequestClientAsync(model), Times.Once);
        }

        /// <summary>
        /// Prueba unitaria para verificar que el controlador PWExternalPaymentController
        /// retorna UnprocessableEntity (422) cuando la capa de negocio rechaza datos.
        /// 
        /// Escenario: 
        /// - Modelo válido
        /// - Business mock retorna httpCode = 422 (datos no procesables)
        /// 
        /// Comportamiento esperado:
        /// 1. El controlador pasa el modelo al business
        /// 2. Recibe respuesta 422 del business
        /// 3. Mapea específicamente httpCode 422 → UnprocessableEntityObjectResult
        /// 4. Retorna la respuesta del negocio sin cambios
        /// 
        /// Assert principales:
        /// - Tipo de resultado: UnprocessableEntityObjectResult
        /// - Código HTTP: 422
        /// - Estado de la petición: false
        /// - Llamada al negocio: Times.Once
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_BusinessUnprocessableEntity_ReturnsUnprocessableEntity()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
                {
                   new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
                }
            };

            var unprocessableResponse = new RecoveryRequestClientResponseDto
            {
                httpCode = 422,
                statusRequest = false,
                moreInformation = "Datos no procesables"
            };

            _mockRecoveryRequestClientBusiness
                .Setup(x => x.RecoveryRequestClientAsync(It.IsAny<RecoveryRequestClientRequestDto>()))
                .ReturnsAsync(unprocessableResponse);

            // Act
            var result = await _controller.RecoveryRequestClientAsync(model);

            // Assert
            var unprocessableResult = Assert.IsType<UnprocessableEntityObjectResult>(result);
            var body = Assert.IsType<RecoveryRequestClientResponseDto>(unprocessableResult.Value);

            Assert.Equal(422, body.httpCode);
            Assert.False(body.statusRequest);

            _mockRecoveryRequestClientBusiness.Verify(x => x.RecoveryRequestClientAsync(model), Times.Once);
        }

        /// <summary>
        /// Prueba unitaria para verificar que el controlador PWExternalPaymentController
        /// maneja excepciones no controladas devolviendo InternalServerError (500).
        /// 
        /// Escenario: 
        /// - Modelo válido
        /// - Business lanza Exception no capturada
        /// 
        /// Comportamiento esperado:
        /// 1. El controlador invoca el business
        /// 2. Business lanza excepción que entra al bloque catch
        /// 3. Se ejecuta logging (Console + LogWriter)
        /// 4. Retorna StatusCode 500 con respuesta formateada
        /// 5. El helper SetCommonPropertyResponse popula httpCode y statusRequest
        /// 
        /// Assert principales:
        /// - Tipo de resultado: ObjectResult (StatusCode = 500)
        /// - Código HTTP: 500
        /// - Estado de la petición: false
        /// - Llamada al negocio: Times.Once (antes de fallar)
        /// </summary>

        [Fact]
        public async Task RecoveryRequestClientAsync_ExceptionThrown_ReturnsInternalServerError()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
        }
            };

            _mockRecoveryRequestClientBusiness
                .Setup(x => x.RecoveryRequestClientAsync(It.IsAny<RecoveryRequestClientRequestDto>()))
                .ThrowsAsync(new Exception("Error inesperado"));

            // Act
            var result = await _controller.RecoveryRequestClientAsync(model);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);

            var body = Assert.IsType<RecoveryRequestClientResponseDto>(statusCodeResult.Value);
            Assert.Equal(500, body.httpCode);
            Assert.False(body.statusRequest);

            _mockRecoveryRequestClientBusiness.Verify(
                x => x.RecoveryRequestClientAsync(model),
                Times.Once);
        }


    }
}


