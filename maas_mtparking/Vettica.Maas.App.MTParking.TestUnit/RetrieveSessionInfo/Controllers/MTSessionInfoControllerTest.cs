using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Api.Controllers;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;
using Xunit;

namespace Vettica.MaasApp.MTParking.TestUnit.RetrieveSessionInfo.Controllers
{
    public class MTSessionControllerTests
    {
        private readonly Mock<IGetPlaceBusiness> _mockGetPlaceBusiness;
        private readonly Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private readonly Mock<IGetPlaceByIdBusiness> _mockGetPlaceByIdBusiness;
        private readonly Mock<IRetrieveSessionInfoBusiness> _mockRetrieveSessionInfoBusiness;
        private readonly Mock<ILogger<MTSessionController>> _mockLogger;
        private readonly MTSessionController _controller;



        public MTSessionControllerTests()
        {
            _mockLogger = new Mock<ILogger<MTSessionController>>();
            _mockGetPlaceBusiness = new Mock<IGetPlaceBusiness>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockGetPlaceByIdBusiness = new Mock<IGetPlaceByIdBusiness>();
            _mockRetrieveSessionInfoBusiness = new Mock<IRetrieveSessionInfoBusiness>();

            // Configurar el HttpContextAccessor mock
            SetupHttpContextAccessor();

            // Crear el controlador con todos los mocks
            _controller = new MTSessionController(
                logger: _mockLogger.Object,
                getPlaceBusiness: _mockGetPlaceBusiness.Object,
                httpContextAccessor: _mockHttpContextAccessor.Object,
                getPlaceByIdBusiness: _mockGetPlaceByIdBusiness.Object,
                retrieveSessionInfoBusiness: _mockRetrieveSessionInfoBusiness.Object
            );
        }

        private void SetupHttpContextAccessor()
        {
            var mockHttpContext = new Mock<HttpContext>();
            var mockRequest = new Mock<HttpRequest>();

            // Configurar RouteValues para que _controllerName se establezca correctamente
            var routeValues = new Microsoft.AspNetCore.Routing.RouteValueDictionary
            {
                { "controller", "MTSession" }
            };

            mockHttpContext.Setup(c => c.Request).Returns(mockRequest.Object);
            mockRequest.Setup(r => r.RouteValues).Returns(routeValues);
            _mockHttpContextAccessor.Setup(a => a.HttpContext).Returns(mockHttpContext.Object);
        }

        // ==============================================
        // TEST 1: Modelo null
        // ==============================================
        [Fact]
        public async Task RetrieveSessionInfoAsync_ReturnsBadRequest_WhenModelIsNull()
        {
            // Arrange
            var request = (RetrieveSessionInfoRequestDto)null;

            // Act
            var result = await _controller.RetrieveSessionInfoAsync(request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, badRequestResult.StatusCode);

            var response = Assert.IsType<RetrieveSessionInfoResponseDto>(badRequestResult.Value);
            Assert.Equal(400, response.httpCode);
            Assert.False(response.statusRequest);
            Assert.Equal("El modelo no puede ser vacio", response.moreInformation);
            Assert.Null(response.data);
        }

        // ==============================================
        // TEST 2: Business retorna éxito (200)
        // ==============================================
        [Fact]
        public async Task RetrieveSessionInfoAsync_ReturnsOk_WhenBusinessReturnsSuccess()
        {
            // Arrange
            var request = new RetrieveSessionInfoRequestDto
            {
                data = new List<SessionInfoRequest>
                {
                    new SessionInfoRequest
                    {
                        maasAppId = "TEST-001",
                        maasAppIdParent = "PARENT-001"
                    }
                }
            };

            var businessResponse = new RetrieveSessionInfoResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                moreInformation = "Success",
                data = new List<RetrieveSessionInfoResponse>()
            };

            _mockRetrieveSessionInfoBusiness
                .Setup(b => b.RetrieveSessionInfoBusinessAsync(request))
                .ReturnsAsync(businessResponse);

            // Act
            var result = await _controller.RetrieveSessionInfoAsync(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);

            var response = Assert.IsType<RetrieveSessionInfoResponseDto>(okResult.Value);
            Assert.Equal(200, response.httpCode);
            Assert.True(response.statusRequest);
            Assert.Equal("Success", response.moreInformation);
        }

        // ==============================================
        // TEST 3: Business retorna error (400)
        // ==============================================
        [Fact]
        public async Task RetrieveSessionInfoAsync_ReturnsBadRequest_WhenBusinessReturnsError()
        {
            // Arrange
            var request = new RetrieveSessionInfoRequestDto
            {
                data = new List<SessionInfoRequest>
                {
                    new SessionInfoRequest { maasAppId = "TEST-001" }
                }
            };

            var businessResponse = new RetrieveSessionInfoResponseDto
            {
                httpCode = 400,
                statusRequest = false,
                moreInformation = "Solicitud inválida",
                data = null
            };

            _mockRetrieveSessionInfoBusiness
                .Setup(b => b.RetrieveSessionInfoBusinessAsync(request))
                .ReturnsAsync(businessResponse);

            // Act
            var result = await _controller.RetrieveSessionInfoAsync(request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, badRequestResult.StatusCode);

            var response = Assert.IsType<RetrieveSessionInfoResponseDto>(badRequestResult.Value);
            Assert.Equal(400, response.httpCode);
            Assert.False(response.statusRequest);
            Assert.Equal("Solicitud inválida", response.moreInformation);
        }

        // ==============================================
        // TEST 4: Business lanza excepción
        // ==============================================
        [Fact]
        public async Task RetrieveSessionInfoAsync_ReturnsInternalServerError_WhenBusinessThrowsException()
        {
            // Arrange
            var request = new RetrieveSessionInfoRequestDto
            {
                data = new List<SessionInfoRequest>
                {
                    new SessionInfoRequest { maasAppId = "TEST-001" }
                }
            };

            var exceptionMessage = "Database connection failed";

            _mockRetrieveSessionInfoBusiness
                .Setup(b => b.RetrieveSessionInfoBusinessAsync(request))
                .ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await _controller.RetrieveSessionInfoAsync(request);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);

            var response = Assert.IsType<RetrieveSessionInfoResponseDto>(statusCodeResult.Value);
            Assert.Equal(500, response.httpCode);
            Assert.False(response.statusRequest);
            Assert.Contains(exceptionMessage, response.moreInformation);
        }

        // ==============================================
        // TEST 5: Diferentes códigos de éxito (200-299)
        // ==============================================
        [Theory]
        [InlineData(200)]
        [InlineData(201)]
        [InlineData(204)]
        [InlineData(299)]
        public async Task RetrieveSessionInfoAsync_ReturnsOk_ForAllSuccessCodes(int httpCode)
        {
            // Arrange
            var request = new RetrieveSessionInfoRequestDto
            {
                data = new List<SessionInfoRequest>()
            };

            var businessResponse = new RetrieveSessionInfoResponseDto
            {
                httpCode = httpCode,
                statusRequest = true,
                moreInformation = "Success"
            };

            _mockRetrieveSessionInfoBusiness
                .Setup(b => b.RetrieveSessionInfoBusinessAsync(request))
                .ReturnsAsync(businessResponse);

            // Act
            var result = await _controller.RetrieveSessionInfoAsync(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);

            var response = Assert.IsType<RetrieveSessionInfoResponseDto>(okResult.Value);
            Assert.Equal(httpCode, response.httpCode);
            Assert.True(response.statusRequest);
        }

        // ==============================================
        // TEST 6: Business retorna 404 (debe ser BadRequest)
        // ==============================================
        [Fact]
        public async Task RetrieveSessionInfoAsync_ReturnsBadRequest_WhenBusinessReturns404()
        {
            // Arrange
            var request = new RetrieveSessionInfoRequestDto
            {
                data = new List<SessionInfoRequest>
                {
                    new SessionInfoRequest { maasAppId = "NOT-FOUND" }
                }
            };

            var businessResponse = new RetrieveSessionInfoResponseDto
            {
                httpCode = 404, // Fuera del rango 200-299
                statusRequest = false,
                moreInformation = "No encontrado"
            };

            _mockRetrieveSessionInfoBusiness
                .Setup(b => b.RetrieveSessionInfoBusinessAsync(request))
                .ReturnsAsync(businessResponse);

            // Act
            var result = await _controller.RetrieveSessionInfoAsync(request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, badRequestResult.StatusCode);

            var response = Assert.IsType<RetrieveSessionInfoResponseDto>(badRequestResult.Value);
            Assert.Equal(404, response.httpCode); // Mantiene el código original
            Assert.False(response.statusRequest);
        }
    }
}