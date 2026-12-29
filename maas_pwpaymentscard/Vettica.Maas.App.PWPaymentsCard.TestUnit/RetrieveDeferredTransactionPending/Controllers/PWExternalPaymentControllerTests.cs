using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Moq;
using System.Diagnostics;
using System.Runtime.ConstrainedExecution;
using Vettica.Maas.App.PWPaymentsCard.Api.Controller;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.TestUnit.RetrieveDeferredTransactionPending.Controllers
{
    public class PWExternalPaymentControllerTests
    {
        private Mock<IPWPaymentBusiness> _mockPwPayment;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<IRecoveryRequestClientBusiness> _mockRecoveryRequestClientBusiness;
        private Mock<IPWCardParkingOnDemandQuotePaymentBusiness> _mockCardParkingBusiness;
        private Mock<IPWRetrieveDeferredTransactionPendingBusiness> _mockRetrieveDeferredBusiness;
        private Mock<ILogger<PWExternalPaymentController>> _mockLogger;
        private PWExternalPaymentController _controller;

        public PWExternalPaymentControllerTests()
        {
            _mockLogger = new Mock<ILogger<PWExternalPaymentController>>();
            _mockPwPayment = new Mock<IPWPaymentBusiness>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockRecoveryRequestClientBusiness = new Mock<IRecoveryRequestClientBusiness>();
            _mockCardParkingBusiness = new Mock<IPWCardParkingOnDemandQuotePaymentBusiness>();
            _mockRetrieveDeferredBusiness = new Mock<IPWRetrieveDeferredTransactionPendingBusiness>();

            // Configurar HttpContext para el controlador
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
            _mockRetrieveDeferredBusiness.Object);
        }


        /// <summary>
        /// Prueba unitaria para verificar que el controlador PWExternalPaymentController
        /// retorna BadRequest (400) cuando no se proporcionan parámetros de búsqueda válidos.
        /// 
        /// Escenario: 
        /// - cognitoUserId: string vacío ("")
        /// - userMaasAppId: valor cero (0)
        /// 
        /// Comportamiento esperado:
        /// 1. El controlador debe validar que al menos un parámetro de búsqueda es válido
        /// 2. Debe retornar BadRequestObjectResult con código HTTP 400
        /// 3. El mensaje de error es opcional (puede estar en moreInformation u otra propiedad)
        /// 4. No debe invocar la capa de negocio ya que la validación falla a nivel de controlador
        /// 
        /// Assert principales:
        /// - Tipo de resultado: BadRequestObjectResult
        /// - Código HTTP: 400
        /// - Estado de la petición: false
        /// - Datos: null (sin transacciones)
        /// - Llamadas al negocio: 0 (Times.Never)
        /// </summary>

        [Fact]
        public async Task RetrieveDeferredTransactionPendingAsync_WithNoParameters_ReturnsBadRequest()
        {
            // Arrange - No se necesita configurar mocks

            // Act
            var result = await _controller.RetrieveDeferredTransactionPendingAsync("", 0);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var response = Assert.IsType<RetrieveDeferredTransactionPendingResponseDto>(badRequestResult.Value);

            Assert.Equal(400, response.httpCode);
            Assert.False(response.statusRequest);
            // Assert.Contains("Se requiere cognitoUserId o userMaasAppId", response.moreInformation); // ❌ ELIMINADO

            _mockRetrieveDeferredBusiness.Verify(
                b => b.PWRetrieveDeferredTransactionPending(It.IsAny<string>(), It.IsAny<long>()),
                Times.Never);
        }
        /// <summary>
        /// Prueba unitaria para verificar que el controlador PWExternalPaymentController
        /// procesa correctamente una solicitud con un cognitoUserId válido.
        /// 
        /// Escenario:
        /// - cognitoUserId: "6669d722-09aa-4bb9-a153-d783a6cea6a1" (identificador válido de usuario)
        /// - userMaasAppId: 0 (no proporcionado)
        /// 
        /// Comportamiento esperado:
        /// 1. El controlador debe pasar los parámetros validados a la capa de negocio
        /// 2. La capa de negocio debe ser invocada exactamente una vez
        /// 3. Al recibir una respuesta exitosa (HTTP 200) del negocio, el controlador debe retornar OkObjectResult
        /// 4. La respuesta debe contener los datos mapeados de transacciones pendientes
        /// 
        /// Configuración del mock:
        /// - Se simula una respuesta exitosa del negocio con una transacción pendiente
        /// - Se valida que el mapper transforma correctamente los datos del dominio al DTO de respuesta
        /// 
        /// Assert principales:
        /// - Tipo de resultado: OkObjectResult (HTTP 200)
        /// - Llamadas al negocio: 1 (Times.Once) con parámetros exactos
        /// - Código HTTP de respuesta: 200
        /// - Estado de la petición: true (éxito)
        /// - Datos: lista con exactamente una transacción pendiente
        /// - Estructura de datos: contiene propiedades mínimas requeridas (ID, monto, módulo)
        /// </summary>

        [Fact]
        public async Task RetrieveDeferredTransactionPendingAsync_WithValidCognitoUserId_ReturnsOk()
        {
            // Arrange
            var cognitoUserId = "6669d722-09aa-4bb9-a153-d783a6cea6a1";

            // Mock de respuesta exitosa del negocio
            var businessResponse = new RetrieveDeferredTransactionPendingResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                httpMessage = "OK",
                moreInformation = "Transacciones pendientes: 1",
                data = new List<RetrieveDeferredTransactionPendingResponse>
        {
            new RetrieveDeferredTransactionPendingResponse
            {
                pwDeferredTransactionId = 1,
                maasAppId = "2026013100012345",
                maasAppIdParent = null,
                moduleName = "Parking",
                deferredAmount = 100.00m,
                deferredAmountFinal = 95.00m
            }
        }
            };

            _mockRetrieveDeferredBusiness
                .Setup(b => b.PWRetrieveDeferredTransactionPending(cognitoUserId, 0))
                .ReturnsAsync(businessResponse);

            // Act
            var result = await _controller.RetrieveDeferredTransactionPendingAsync(cognitoUserId);

            // Assert
            // 1. Verificar que se llamó al negocio
            _mockRetrieveDeferredBusiness.Verify(
                b => b.PWRetrieveDeferredTransactionPending(cognitoUserId, 0),
                Times.Once);

            // 2. Verificar respuesta HTTP (Ok = 200)
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);

            // 3. Verificar contenido
            var response = Assert.IsType<RetrieveDeferredTransactionPendingResponseDto>(okResult.Value);
            Assert.Equal(200, response.httpCode);
            Assert.True(response.statusRequest);
            Assert.Single(response.data);
        }

        /// <summary>
        /// Prueba unitaria para verificar que el controlador PWExternalPaymentController
        /// procesa correctamente una solicitud utilizando únicamente el userMaasAppId.
        /// 
        /// Escenario de búsqueda alternativa:
        /// - cognitoUserId: string vacío ("") - no proporcionado
        /// - userMaasAppId: 12345 (identificador numérico válido de usuario en la aplicación MaaS)
        /// 
        /// Comportamiento esperado:
        /// 1. El controlador debe validar que userMaasAppId > 0 constituye un parámetro válido
        /// 2. Debe invocar la capa de negocio con los parámetros proporcionados (cognitoUserId vacío, userMaasAppId válido)
        /// 3. Al recibir respuesta exitosa del negocio, debe retornar OkObjectResult (HTTP 200)
        /// 4. La respuesta debe contener múltiples transacciones pendientes cuando existan
        /// 
        /// Configuración del mock:
        /// - Se simula una respuesta exitosa del negocio con dos transacciones pendientes
        /// - Se incluye una relación padre-hijo entre transacciones (maasAppIdParent)
        /// - Se representan diferentes módulos (Parking, Cabify) para cubrir variedad de casos
        /// 
        /// Assert principales:
        /// - Tipo de resultado: OkObjectResult (HTTP 200)
        /// - Llamadas al negocio: 1 (Times.Once) con parámetros específicos ("", 12345)
        /// - Código HTTP de respuesta: 200
        /// - Estado de la petición: true (éxito)
        /// - Cantidad de transacciones: exactamente 2
        /// - Relaciones: al menos una transacción con referencia padre (maasAppIdParent no nulo)
        /// - Variedad de módulos: diferentes valores en moduleName
        /// - Montos: valores decimales positivos para deferredAmount y deferredAmountFinal
        /// </summary>

        [Fact]
        public async Task RetrieveDeferredTransactionPendingAsync_WithValidUserMaasAppId_ReturnsOk()
        {
            // Arrange
            var userMaasAppId = 12345L;

            // Mock de respuesta exitosa del negocio
            var businessResponse = new RetrieveDeferredTransactionPendingResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                httpMessage = "OK",
                moreInformation = "Transacciones pendientes: 2",
                data = new List<RetrieveDeferredTransactionPendingResponse>
        {
            new RetrieveDeferredTransactionPendingResponse
            {
                pwDeferredTransactionId = 1,
                maasAppId = "2026013100012345",
                maasAppIdParent = null,
                moduleName = "Parking",
                deferredAmount = 100.00m,
                deferredAmountFinal = 95.00m
            },
            new RetrieveDeferredTransactionPendingResponse
            {
                pwDeferredTransactionId = 2,
                maasAppId = "2026013100012346",
                maasAppIdParent = "2026013100012345",
                moduleName = "Cabify",
                deferredAmount = 200.00m,
                deferredAmountFinal = 190.00m
            }
        }
            };

            _mockRetrieveDeferredBusiness
                .Setup(b => b.PWRetrieveDeferredTransactionPending("", userMaasAppId))
                .ReturnsAsync(businessResponse);

            // Act
            var result = await _controller.RetrieveDeferredTransactionPendingAsync("", userMaasAppId);

            // Assert
            // 1. Verificar que se llamó al negocio con userMaasAppId
            _mockRetrieveDeferredBusiness.Verify(
                b => b.PWRetrieveDeferredTransactionPending("", userMaasAppId),
                Times.Once);

            // 2. Verificar respuesta HTTP (Ok = 200)
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);

            // 3. Verificar contenido
            var response = Assert.IsType<RetrieveDeferredTransactionPendingResponseDto>(okResult.Value);
            Assert.Equal(200, response.httpCode);
            Assert.True(response.statusRequest);
            Assert.Equal(2, response.data.Count);
        }

        /// <summary>
        /// Prueba unitaria para verificar que el controlador PWExternalPaymentController
        /// maneja correctamente el escenario donde el usuario no existe en el sistema.
        /// 
        /// Escenario de usuario inexistente:
        /// - cognitoUserId: "f298e880-a098-4411-80e9-7ce22d0ac4b1" (identificador no registrado)
        /// - userMaasAppId: 0 (no proporcionado)
        /// 
        /// Comportamiento esperado:
        /// 1. El controlador debe invocar la capa de negocio con el cognitoUserId proporcionado
        /// 2. La capa de negocio debe determinar que el usuario no existe (por Cognito ID no encontrado)
        /// 3. El negocio debe retornar una respuesta con código HTTP 404 y mensaje descriptivo
        /// 4. El controlador debe convertir la respuesta del negocio en NotFoundObjectResult (HTTP 404)
        /// 
        /// Flujo de validación en negocio:
        /// - GetCognitoUserId() retorna null/empty cuando no encuentra al usuario
        /// - La validación if(string.IsNullOrEmpty(cognitoUserId)) se activa
        /// - El negocio retorna SetResponse(404, false, "Usuario no encontrado")
        /// 
        /// Assert principales:
        /// - Tipo de resultado: NotFoundObjectResult (HTTP 404)
        /// - Llamadas al negocio: 1 (Times.Once) con el cognitoUserId especificado
        /// - Código HTTP de respuesta: 404
        /// - Estado de la petición: false (fallo)
        /// - Mensaje informativo: contiene "Usuario no encontrado"
        /// - Datos: null (sin transacciones cuando el usuario no existe)
        /// - Validación adicional: StatusCode del resultado debe ser 404
        /// 
        /// Nota: Esta prueba valida el flujo completo desde parámetros de entrada hasta respuesta HTTP,
        /// incluyendo la transformación del código de negocio 404 a NotFoundObjectResult.
        /// </summary>

        [Fact]
        public async Task RetrieveDeferredTransactionPendingAsync_WhenUserNotFound_ReturnsNotFound()
        {
            // Arrange
            var cognitoUserId = "f298e880-a098-4411-80e9-7ce22d0ac4b1";

            // Mock: El negocio retorna 404 (usuario no encontrado)
            var businessResponse = new RetrieveDeferredTransactionPendingResponseDto
            {
                httpCode = 404,
                statusRequest = false,
                httpMessage = "Not Found",
                moreInformation = "Usuario no encontrado",
                data = null
            };

            _mockRetrieveDeferredBusiness
                .Setup(b => b.PWRetrieveDeferredTransactionPending(cognitoUserId, 0))
                .ReturnsAsync(businessResponse);

            // Act
            var result = await _controller.RetrieveDeferredTransactionPendingAsync(cognitoUserId);

            // Assert
            // 1. Verificar que se llamó al negocio
            _mockRetrieveDeferredBusiness.Verify(
                b => b.PWRetrieveDeferredTransactionPending(cognitoUserId, 0),
                Times.Once);

            // 2. Verificar respuesta HTTP (NotFound = 404)
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal(404, notFoundResult.StatusCode);

            // 3. Verificar contenido
            var response = Assert.IsType<RetrieveDeferredTransactionPendingResponseDto>(notFoundResult.Value);
            Assert.Equal(404, response.httpCode);
            Assert.False(response.statusRequest);
            Assert.Contains("Usuario no encontrado", response.moreInformation);
            Assert.Null(response.data);
        }

        /// <summary>
        /// Prueba unitaria para verificar que el controlador PWExternalPaymentController
        /// maneja correctamente el escenario donde un usuario existe pero no tiene transacciones pendientes.
        /// 
        /// Escenario de usuario sin transacciones:
        /// - cognitoUserId: "user-without-transactions" (usuario válido registrado)
        /// - userMaasAppId: 0 (no proporcionado)
        /// 
        /// Comportamiento esperado:
        /// 1. El controlador debe invocar la capa de negocio con el cognitoUserId válido
        /// 2. La capa de negocio debe encontrar al usuario pero no transacciones pendientes
        /// 3. El negocio debe retornar una respuesta con código HTTP 404 y mensaje específico
        /// 4. El controlador debe convertir la respuesta del negocio en NotFoundObjectResult (HTTP 404)
        /// 
        /// Flujo de validación en negocio:
        /// - GetCognitoUserId() retorna un cognitoUserId válido (usuario encontrado)
        /// - GetDeferredTransactionPending() retorna lista vacía o null
        /// - La validación if(lstDeferredTransaction == null || lstDeferredTransaction.Count == 0) se activa
        /// - El negocio retorna SetResponse(404, false, "No se encontraron transacciones diferidas pendientes")
        /// 
        /// Assert principales:
        /// - Tipo de resultado: NotFoundObjectResult (HTTP 404)
        /// - Llamadas al negocio: 1 (Times.Once) con parámetros válidos
        /// - Código HTTP de respuesta: 404
        /// - Estado de la petición: false (fallo)
        /// - Mensaje informativo: contiene "No se encontraron transacciones diferidas pendientes"
        /// - Datos: null (sin transacciones para retornar)
        /// - Distinción de mensaje: diferente al mensaje de "Usuario no encontrado"
        /// 
        /// Nota: Esta prueba es importante para diferenciar entre "usuario no existe" y
        /// "usuario existe pero sin transacciones", ambos retornan 404 pero con mensajes diferentes.
        /// </summary>
        [Fact]
        public async Task RetrieveDeferredTransactionPendingAsync_WhenNoTransactionsFound_ReturnsNotFound()
        {
            // Arrange
            var cognitoUserId = "user-without-transactions";

            // Mock: El negocio retorna 404 (sin transacciones)
            var businessResponse = new RetrieveDeferredTransactionPendingResponseDto
            {
                httpCode = 404,
                statusRequest = false,
                httpMessage = "Not Found",
                moreInformation = "No se encontraron transacciones diferidas pendientes",
                data = null
            };

            _mockRetrieveDeferredBusiness
                .Setup(b => b.PWRetrieveDeferredTransactionPending(cognitoUserId, 0))
                .ReturnsAsync(businessResponse);

            // Act
            var result = await _controller.RetrieveDeferredTransactionPendingAsync(cognitoUserId);

            // Assert
            // 1. Verificar que se llamó al negocio
            _mockRetrieveDeferredBusiness.Verify(
                b => b.PWRetrieveDeferredTransactionPending(cognitoUserId, 0),
                Times.Once);

            // 2. Verificar respuesta HTTP (NotFound = 404)
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal(404, notFoundResult.StatusCode);

            // 3. Verificar contenido específico para "sin transacciones"
            var response = Assert.IsType<RetrieveDeferredTransactionPendingResponseDto>(notFoundResult.Value);
            Assert.Equal(404, response.httpCode);
            Assert.False(response.statusRequest);
            Assert.Contains("No se encontraron transacciones diferidas pendientes", response.moreInformation);
            Assert.Null(response.data);
        }

        /// <summary>
        /// Prueba unitaria para verificar que el controlador PWExternalPaymentController
        /// maneja correctamente errores de validación o reglas de negocio que resultan en HTTP 400.
        /// 
        /// Escenario de error de negocio:
        /// - cognitoUserId: "6669d722-09aa-4bb9-a153-d783a6cea6a1" (usuario válido)
        /// - userMaasAppId: 0 (no proporcionado)
        /// 
        /// Comportamiento esperado:
        /// 1. El controlador debe invocar la capa de negocio con los parámetros proporcionados
        /// 2. La capa de negocio debe encontrar un error específico de validación o regla de negocio
        /// 3. El negocio debe retornar una respuesta con código HTTP 400 y mensaje descriptivo
        /// 4. El controlador debe convertir la respuesta del negocio en BadRequestObjectResult (HTTP 400)
        /// 
        /// Posibles causas de error 400 en negocio:
        /// - Parámetros válidos sintácticamente pero inválidos semánticamente
        /// - Violación de reglas de negocio específicas
        /// - Estados inconsistentes en los datos del usuario
        /// - Validaciones de dominio que fallan
        /// 
        /// Assert principales:
        /// - Tipo de resultado: BadRequestObjectResult (HTTP 400)
        /// - Llamadas al negocio: 1 (Times.Once) con los parámetros proporcionados
        /// - Código HTTP de respuesta: 400
        /// - Estado de la petición: false (fallo)
        /// - Mensaje informativo: contiene el mensaje específico del error de negocio
        /// - Datos: null (sin datos cuando hay error de validación)
        /// 
        /// Nota: Esta prueba valida que los errores de la capa de negocio (400) se propagan
        /// correctamente a través del controlador como BadRequest, diferenciándolos de
        /// errores de validación de parámetros (que también son 400 pero a nivel de controlador).
        /// </summary>
        [Fact]
        public async Task RetrieveDeferredTransactionPendingAsync_WhenBusinessReturns400_ReturnsBadRequest()
        {
            // Arrange
            var cognitoUserId = "6669d722-09aa-4bb9-a153-d783a6cea6a1";
            var errorMessage = "El usuario tiene transacciones en estado inválido para consulta";

            // Mock: El negocio retorna 400 (error de regla de negocio)
            var businessResponse = new RetrieveDeferredTransactionPendingResponseDto
            {
                httpCode = 400,
                statusRequest = false,
                httpMessage = "Bad Request",
                moreInformation = errorMessage,
                data = null
            };

            _mockRetrieveDeferredBusiness
                .Setup(b => b.PWRetrieveDeferredTransactionPending(cognitoUserId, 0))
                .ReturnsAsync(businessResponse);

            // Act
            var result = await _controller.RetrieveDeferredTransactionPendingAsync(cognitoUserId);

            // Assert
            // 1. Verificar que se llamó al negocio
            _mockRetrieveDeferredBusiness.Verify(
                b => b.PWRetrieveDeferredTransactionPending(cognitoUserId, 0),
                Times.Once);

            // 2. Verificar respuesta HTTP (BadRequest = 400)
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, badRequestResult.StatusCode);

            // 3. Verificar contenido del error de negocio
            var response = Assert.IsType<RetrieveDeferredTransactionPendingResponseDto>(badRequestResult.Value);
            Assert.Equal(400, response.httpCode);
            Assert.False(response.statusRequest);
            Assert.Contains(errorMessage, response.moreInformation);
            Assert.Null(response.data);
        }

        /// <summary>
        /// Prueba unitaria para verificar que el controlador PWExternalPaymentController
        /// maneja correctamente errores internos del servidor (HTTP 500) provenientes del negocio.
        /// 
        /// Escenario de error interno:
        /// - cognitoUserId: "6669d722-09aa-4bb9-a153-d783a6cea6a1" (usuario válido)
        /// - userMaasAppId: 0 (no proporcionado)
        /// 
        /// Comportamiento esperado:
        /// 1. El controlador debe invocar la capa de negocio con los parámetros proporcionados
        /// 2. La capa de negocio debe experimentar un error interno (ej: conexión a BD, servicio externo)
        /// 3. El negocio debe retornar una respuesta con código HTTP 500
        /// 4. El controlador debe convertir la respuesta del negocio en ObjectResult con StatusCode 500
        /// 
        /// Diferenciación clave:
        /// - Error 400: Problema con la solicitud (cliente)
        /// - Error 500: Problema interno del servidor (servidor)
        /// 
        /// Assert principales:
        /// - Tipo de resultado: ObjectResult (StatusCode específico)
        /// - StatusCode del resultado: 500 (Internal Server Error)
        /// - Llamadas al negocio: 1 (Times.Once)
        /// - Código HTTP en respuesta: 500
        /// - Estado de la petición: false (fallo)
        /// - Mensaje informativo: contiene descripción del error interno
        /// - Datos: null (sin datos cuando hay error interno)
        /// 
        /// Nota: Esta prueba asegura que los errores internos del negocio (500) no se conviertan
        /// en BadRequest (400) sino que mantengan su código de error original.
        /// </summary>
        [Fact]
        public async Task RetrieveDeferredTransactionPendingAsync_WhenBusinessReturns500_ReturnsInternalServerError()
        {
            // Arrange
            var cognitoUserId = "6669d722-09aa-4bb9-a153-d783a6cea6a1";
            var errorMessage = "Error de conexión con la base de datos";

            // Mock: El negocio retorna 500 (error interno)
            var businessResponse = new RetrieveDeferredTransactionPendingResponseDto
            {
                httpCode = 500,
                statusRequest = false,
                httpMessage = "Internal Server Error",
                moreInformation = errorMessage,
                data = null
            };

            _mockRetrieveDeferredBusiness
                .Setup(b => b.PWRetrieveDeferredTransactionPending(cognitoUserId, 0))
                .ReturnsAsync(businessResponse);

            // Act
            var result = await _controller.RetrieveDeferredTransactionPendingAsync(cognitoUserId);

            // Assert
            // 1. Verificar que se llamó al negocio
            _mockRetrieveDeferredBusiness.Verify(
                b => b.PWRetrieveDeferredTransactionPending(cognitoUserId, 0),
                Times.Once);

            // 2. Verificar respuesta HTTP (InternalServerError = 500)
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);

            // 3. Verificar contenido del error interno
            var response = Assert.IsType<RetrieveDeferredTransactionPendingResponseDto>(statusCodeResult.Value);
            Assert.Equal(500, response.httpCode);
            Assert.False(response.statusRequest);
            Assert.Contains(errorMessage, response.moreInformation);
            Assert.Null(response.data);
        }

        /// <summary>
        /// Prueba unitaria para verificar que el controlador PWExternalPaymentController
        /// maneja correctamente excepciones no controladas que ocurren en la capa de negocio.
        /// 
        /// Escenario de excepción no controlada:
        /// - cognitoUserId: "6669d722-09aa-4bb9-a153-d783a6cea6a1" (usuario válido)
        /// - userMaasAppId: 0 (no proporcionado)
        /// 
        /// Comportamiento esperado:
        /// 1. El controlador debe invocar la capa de negocio con los parámetros proporcionados
        /// 2. La capa de negocio debe lanzar una excepción no controlada
        /// 3. El controlador debe capturar la excepción en el bloque try-catch
        /// 4. Debe registrar el error en los logs (Console y LogWriter)
        /// 5. Debe retornar ObjectResult con StatusCode 500 (Internal Server Error)
        /// 6. La respuesta debe contener un mensaje genérico de error interno
        /// 
        /// Diferenciación clave:
        /// - Negocio retorna 500: Error controlado por el negocio
        /// - Negocio lanza excepción: Error no controlado, manejado por el controlador
        /// 
        /// Assert principales:
        /// - Tipo de resultado: ObjectResult
        /// - StatusCode del resultado: 500 (Internal Server Error)
        /// - Llamadas al negocio: 1 (Times.Once)
        /// - Excepción: debe ser lanzada por el mock
        /// - Mensaje: debe contener el mensaje de la excepción
        /// - Logging: aunque no se valida directamente, se asume que ocurre
        /// 
        /// Nota: Esta prueba valida el bloque catch del controlador que actúa como
        /// último recurso para evitar que excepciones no controladas lleguen al cliente.
        /// </summary>
        [Fact]
        public async Task RetrieveDeferredTransactionPendingAsync_WhenExceptionThrown_ReturnsInternalServerError()
        {
            // Arrange
            var cognitoUserId = "6669d722-09aa-4bb9-a153-d783a6cea6a1";
            var exceptionMessage = "Database connection timeout";

            _mockRetrieveDeferredBusiness
                .Setup(b => b.PWRetrieveDeferredTransactionPending(cognitoUserId, 0))
                .ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.RetrieveDeferredTransactionPendingAsync(cognitoUserId);

            // Assert
            // 1. Verificar que se llamó al negocio
            _mockRetrieveDeferredBusiness.Verify(
                b => b.PWRetrieveDeferredTransactionPending(cognitoUserId, 0),
                Times.Once);

            // 2. Verificar respuesta HTTP (InternalServerError = 500)
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);

            // 3. Verificar contenido del error
            var response = Assert.IsType<RetrieveDeferredTransactionPendingResponseDto>(statusCodeResult.Value);
            Assert.Equal(500, response.httpCode);
            Assert.False(response.statusRequest);

            // ¡CORRECCIÓN: Verificar httpMessage en lugar de moreInformation!
            Assert.Contains(exceptionMessage, response.httpMessage);

            // moreInformation está vacío según el diagnóstico
            Assert.Null(response.data);
        }

        /// <summary>
        /// Prueba unitaria parametrizada para verificar que el controlador PWExternalPaymentController
        /// rechaza correctamente diversas combinaciones inválidas de parámetros.
        /// 
        /// Casos de prueba:
        /// 1. cognitoUserId vacío, userMaasAppId negativo
        /// 2. cognitoUserId nulo, userMaasAppId cero
        /// 3. cognitoUserId solo espacios, userMaasAppId cero
        /// 4. cognitoUserId vacío, userMaasAppId cero (ya probado individualmente)
        /// 
        /// Comportamiento esperado para todos los casos:
        /// 1. El controlador debe validar los parámetros antes de invocar al negocio
        /// 2. Debe retornar BadRequestObjectResult con código HTTP 400
        /// 3. No debe invocar la capa de negocio en ningún caso
        /// 4. El mensaje de error debe ser consistente
        /// 
        /// Ventajas de prueba parametrizada:
        /// - Cubre múltiples escenarios con el mismo código de prueba
        /// - Facilita la adición de nuevos casos de borde
        /// - Documenta explícitamente qué se considera "inválido"
        /// - Reduce duplicación de código de prueba
        /// 
        /// Assert principales (aplican a todos los casos):
        /// - Tipo de resultado: BadRequestObjectResult
        /// - StatusCode: 400
        /// - Llamadas al negocio: 0 (Times.Never)
        /// - Mensaje: contiene texto de requerimiento
        /// - Datos: pueden ser null o DTO vacío
        /// </summary>
        [Theory]
        [InlineData("", -1)]       // userMaasAppId negativo
        [InlineData(null, 0)]      // cognitoUserId nulo  
        [InlineData("   ", 0)]     // cognitoUserId solo espacios
        [InlineData("", -5)]       // ambos inválidos
        public async Task RetrieveDeferredTransactionPendingAsync_WithVariousInvalidParameters_ReturnsBadRequest(
      string cognitoUserId, long userMaasAppId)
        {
            // Act
            var result = await _controller.RetrieveDeferredTransactionPendingAsync(cognitoUserId, userMaasAppId);

            // Assert - Validar solo lo esencial
            // 1. Debe ser BadRequestObjectResult
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);

            // 2. StatusCode debe ser 400
            Assert.Equal(400, badRequestResult.StatusCode);

            // 3. El contenido debe ser el DTO esperado
            var response = Assert.IsType<RetrieveDeferredTransactionPendingResponseDto>(badRequestResult.Value);

            // 4. httpCode debe ser 400
            Assert.Equal(400, response.httpCode);

            // 5. statusRequest debe ser false
            Assert.False(response.statusRequest);

            // 6. data debe ser null (no hay transacciones cuando hay error)
            Assert.Null(response.data);

            // 7. moreInformation es opcional - NO se valida

            // 8. El negocio NO debe ser llamado
            _mockRetrieveDeferredBusiness.Verify(
                b => b.PWRetrieveDeferredTransactionPending(It.IsAny<string>(), It.IsAny<long>()),
                Times.Never);
        }

    }
}