using Moq;
using Newtonsoft.Json;
using Vettica.Maas.App.PWPaymentsCard.Business.Business;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;
using Xunit;

namespace Vettica.Maas.App.PWPaymentsCard.TestUnit.BinCardType.Business
{
    public class PWBinCardTypeBusinessTests
    {
        private readonly Mock<IPWHttpRequestService> _mockHttpService;
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly PWBinCardTypeBusiness _business;
        private readonly PWAuthSettings _pwAuthSettings;

        public PWBinCardTypeBusinessTests()
        {
            _mockHttpService = new Mock<IPWHttpRequestService>();
            _endPointUrlSettings = new PWEndPointUrlSettings
            {
                BinCardType = "/api/bin/card-type" // Endpoint de prueba
            };

            _pwAuthSettings = new PWAuthSettings
            {
                TerminalIdCabify = Convert.ToInt32("294")
            };

            _business = new PWBinCardTypeBusiness(_pwAuthSettings,
                                                  _endPointUrlSettings,
                                                  _mockHttpService.Object
            );
        }

        // TCCBIN06 — Inconsistencia entre BIN enviado y BIN retornado
        [Fact]
        public async Task BinCardTypeAsync_WhenResponseBinDoesNotMatchRequestBin_Returns422()
        {
            // Arrange
            string identificationNumber = "1234567890"; // BIN de 6 dígitos: 123456

            // Simular respuesta del API externo con BIN diferente (999999 en lugar de 123456)
            var apiResponse = new PWBinCardTypeResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                objJson = JsonConvert.SerializeObject(new BinCardTypeResponse
                {
                    bin = 999999,  // ¡BIN diferente al solicitado!
                    tipo_producto = "CREDIT"
                })
            };

            _mockHttpService
                .Setup(x => x.PostHttpRequestApiTc<PWBinCardTypeRequestDto,
                    PWBinCardTypeResponseDto>(
                        It.IsAny<string>(),
                        It.IsAny<PWBinCardTypeRequestDto>(),
                        It.IsAny<string>()
                    ))
                .ReturnsAsync(apiResponse);

            // Act
            var result = await _business.BinCardTypeAsync(identificationNumber);

            // Assert
            Assert.Equal(422, result.httpCode);
            Assert.False(result.statusRequest);
            Assert.Equal("El bin de la respuesta no coincide con el bin de la solicitud", result.moreInformation);
            Assert.Null(result.data);
        }


        // TCCBIN07 — Timeout del proveedor externo
        [Fact]
        public async Task BinCardTypeAsync_WhenExternalApiTimeout_ThrowsException()
        {
            // Arrange
            string identificationNumber = "1234567890";

            _mockHttpService
                .Setup(x => x.PostHttpRequestApiTc<PWBinCardTypeRequestDto,
                    PWBinCardTypeResponseDto>(
                        It.IsAny<string>(),
                        It.IsAny<PWBinCardTypeRequestDto>(),
                        It.IsAny<string>()
                    ))
                .ThrowsAsync(new TaskCanceledException("Timeout"));

            // Act & Assert
            await Assert.ThrowsAsync<TaskCanceledException>(() =>
                _business.BinCardTypeAsync(identificationNumber));
        }



        // TCCBIN08 — Error >= 500 del proveedor (500, 502, 503, 504)
        [Theory]
        [InlineData(500)]
        [InlineData(502)]
        [InlineData(503)]
        [InlineData(504)]
        public async Task BinCardTypeAsync_WhenExternalApiReturnsHttpErrorGreaterThanOrEqual500_ReturnsError(int httpStatusCode)
        {
            // Arrange
            string identificationNumber = "1234567890";

            // Simular respuesta del API externo con error httpStatusCode
            var apiResponse = new PWBinCardTypeResponseDto
            {
                httpCode = httpStatusCode,
                statusRequest = false,
                httpMessage = $"HTTP {httpStatusCode} Error",
                objJson = $"{{\"error\":\"HTTP {httpStatusCode} error\"}}"
            };

            _mockHttpService
                .Setup(x => x.PostHttpRequestApiTc<
                    Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request.PWBinCardTypeRequestDto,
                    PWBinCardTypeResponseDto>(
                        It.IsAny<string>(),
                        It.IsAny<Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request.PWBinCardTypeRequestDto>(),
                        It.IsAny<string>()
                    ))
                .ReturnsAsync(apiResponse);

            // Act
            var result = await _business.BinCardTypeAsync(identificationNumber);

            // Assert
            Assert.Equal(httpStatusCode, result.httpCode);
            Assert.False(result.statusRequest);
        }

        // TCCBIN13 — API Key inválida (401 Unauthorized)
        [Fact]
        public async Task BinCardTypeAsync_WhenApiKeyInvalid_Returns401Error()
        {
            // Arrange
            string identificationNumber = "1234567890";

            // Simular respuesta del API externo con error 401 (API Key inválida)
            var apiResponse = new PWBinCardTypeResponseDto
            {
                httpCode = 401,
                statusRequest = false,
                httpMessage = "Unauthorized - Invalid API Key",
                objJson = "{\"error\":\"Invalid API Key\"}"
            };

            _mockHttpService
                .Setup(x => x.PostHttpRequestApiTc<
                    Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request.PWBinCardTypeRequestDto,
                    PWBinCardTypeResponseDto>(
                        It.IsAny<string>(),
                        It.IsAny<Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request.PWBinCardTypeRequestDto>(),
                        It.IsAny<string>()
                    ))
                .ReturnsAsync(apiResponse);

            // Act
            var result = await _business.BinCardTypeAsync(identificationNumber);

            // Assert
            Assert.Equal(401, result.httpCode);
            Assert.False(result.statusRequest);
            Assert.Contains("Unauthorized", result.httpMessage, StringComparison.OrdinalIgnoreCase);
        }

    }
}
