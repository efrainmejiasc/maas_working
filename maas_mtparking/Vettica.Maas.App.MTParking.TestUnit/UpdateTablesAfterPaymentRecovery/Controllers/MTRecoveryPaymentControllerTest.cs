using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Api.Controllers;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;
using Xunit;

namespace Vettica.Maas.App.MTParking.TestUnit.UpdateTablesAfterPaymentRecovery.Controllers
{
    public class MTRecoveryPaymentControllerTest
    {
        private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private readonly Mock<IUpdateTablesAfterPaymentRecoveryBussiness> _businessMock;
        private readonly MTRecoveryPaymentController _sut;
        private readonly Mock<ILogger<MTRecoveryPaymentController>> _mockLogger;

        public MTRecoveryPaymentControllerTest()
        {
            _mockLogger = new Mock<ILogger<MTRecoveryPaymentController>>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _businessMock = new Mock<IUpdateTablesAfterPaymentRecoveryBussiness>();

            var httpContext = new DefaultHttpContext();
            httpContext.Request.RouteValues["controller"] = "MTRecoveryPayment";

            _httpContextAccessorMock.Setup(x => x.HttpContext)
                                    .Returns(httpContext);

            _sut = new MTRecoveryPaymentController(
                _mockLogger.Object,
                _httpContextAccessorMock.Object,
                _businessMock.Object);
        }

        [Fact]
        public async Task UpdateTablesAfterPaymentRecoveryAsync_ModelInvalido_Debe_Devolver_BadRequest()
        {
            // Arrange
            UpdateTablesAfterPaymentRecoveryRequestDto model = null;

            // Act
            var result = await _sut.UpdateTablesAfterPaymentRecoveryAsync(model);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal((int)HttpStatusCode.BadRequest, badRequest.StatusCode);

            var body = Assert.IsType<UpdateTablesAfterPaymentRecoveryResponseDto>(badRequest.Value);
            Assert.Equal(400, body.httpCode);
            Assert.False(body.statusRequest);
        }

        [Fact]
        public async Task UpdateTablesAfterPaymentRecoveryAsync_Business_Devuelve_2xx_Debe_Devolver_Ok()
        {
            // Arrange
            var model = new UpdateTablesAfterPaymentRecoveryRequestDto
            {
                data = new List<UpdateTablesAfterPaymentRecoveryRequest>
                {
                    new UpdateTablesAfterPaymentRecoveryRequest
                    {
                        maasAppIdRequest = "MAAS-HEADER-123",
                        amountDebit = 10.5m,
                        details = new List<TransactionsDetailsRequest>
                        {
                            new TransactionsDetailsRequest
                            {
                                maasAppId = "MAAS-SESSION-001",
                                order_uuid = "ORDER-001",
                                status = "CONFIRMED"
                            }
                        }
                    }
                }
            };

            var businessResponse = new UpdateTablesAfterPaymentRecoveryResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                moreInformation = "Procesado.",
                data = Enumerable.Empty<UpdateTablesAfterPaymentRecoveryResponse>().ToList()
            };

            _businessMock
                .Setup(b => b.UpdateTablesAfterPaymentRecoveryAsync(model))
                .ReturnsAsync(businessResponse);

            // Act
            var result = await _sut.UpdateTablesAfterPaymentRecoveryAsync(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);

            var body = Assert.IsType<UpdateTablesAfterPaymentRecoveryResponseDto>(okResult.Value);
            Assert.Equal(200, body.httpCode);
            Assert.True(body.statusRequest);
        }

        [Fact]
        public async Task UpdateTablesAfterPaymentRecoveryAsync_Business_Devuelve_4xx_Debe_Devolver_BadRequest()
        {
            // Arrange
            var model = new UpdateTablesAfterPaymentRecoveryRequestDto
            {
                data = new List<UpdateTablesAfterPaymentRecoveryRequest>
                {
                    new UpdateTablesAfterPaymentRecoveryRequest
                    {
                        maasAppIdRequest = "MAAS-HEADER-123",
                        amountDebit = 0, // no importa aquí
                        details = new List<TransactionsDetailsRequest>()
                    }
                }
            };

            var businessResponse = new UpdateTablesAfterPaymentRecoveryResponseDto
            {
                httpCode = 400,
                statusRequest = false,
                moreInformation = "Error de negocio.",
                data = new List<UpdateTablesAfterPaymentRecoveryResponse>()
            };

            _businessMock
                .Setup(b => b.UpdateTablesAfterPaymentRecoveryAsync(model))
                .ReturnsAsync(businessResponse);

            // Act
            var result = await _sut.UpdateTablesAfterPaymentRecoveryAsync(model);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal((int)HttpStatusCode.BadRequest, badRequest.StatusCode);

            var body = Assert.IsType<UpdateTablesAfterPaymentRecoveryResponseDto>(badRequest.Value);
            Assert.Equal(400, body.httpCode);
            Assert.False(body.statusRequest);
        }
    }
}

