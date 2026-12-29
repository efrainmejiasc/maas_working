using AutoMapper;
using Microsoft.Extensions.Options;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Bussiness.Business;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Xunit;

namespace Vettica.MaasApp.MTParking.TestUnit.RetrieveSessionInfo.Business
{
    public class RetrieveSessionInfoBusinessTests
    {
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<IAplicationRepository> _mockRepo;
        private readonly Mock<IOptions<MTBusinessVariablesSettings>> _mockOptions;
        private readonly RetrieveSessionInfoBusiness _business;

        public RetrieveSessionInfoBusinessTests()
        {
            _mockMapper = new Mock<IMapper>();
            _mockRepo = new Mock<IAplicationRepository>();
            _mockOptions = new Mock<IOptions<MTBusinessVariablesSettings>>();

            // Configurar valores por defecto para options
            var settings = new MTBusinessVariablesSettings
            {
                IntermediateAmount = 3000,
                PorcentOnDemandPayment = 0.10m,
                IvaPorcent = 0.19m,
                MinCommission = 300,
                MaxCommission = 3000,
                PorcentFactorCommission = 1.10m
            };
            _mockOptions.Setup(o => o.Value).Returns(settings);

            _business = new RetrieveSessionInfoBusiness(
                _mockMapper.Object,
                _mockRepo.Object,
                _mockOptions.Object
            );
        }

        // ==============================================
        // TEST 1: Modelo null
        // ==============================================
        [Fact]
        public async Task RetrieveSessionInfoBusinessAsync_ReturnsBadRequest_WhenModelIsNull()
        {
            // Act
            var result = await _business.RetrieveSessionInfoBusinessAsync(null);

            // Assert
            Assert.Equal(400, result.httpCode);
            Assert.False(result.statusRequest);
            Assert.Equal("Solicitud invalida", result.moreInformation);
            Assert.Null(result.data);
        }

        // ==============================================
        // TEST 2: Data vacía
        // ==============================================
        [Fact]
        public async Task RetrieveSessionInfoBusinessAsync_ReturnsBadRequest_WhenDataIsEmpty()
        {
            // Arrange
            var request = new RetrieveSessionInfoRequestDto
            {
                data = new List<SessionInfoRequest>() // Lista vacía
            };

            // Act
            var result = await _business.RetrieveSessionInfoBusinessAsync(request);

            // Assert
            Assert.Equal(400, result.httpCode);
            Assert.False(result.statusRequest);
            Assert.Equal("Solicitud invalida", result.moreInformation);
        }

        // ==============================================
        // TEST 3: Sesión encontrada por maasAppId
        // ==============================================
        [Fact]
        public async Task RetrieveSessionInfoBusinessAsync_ReturnsSession_WhenFoundByMaasAppId()
        {
            // Arrange
            var maasAppId = "APP-001";
            var sessionId = "SESSION-001";

            var request = new RetrieveSessionInfoRequestDto
            {
                data = new List<SessionInfoRequest>
                {
                    new SessionInfoRequest { maasAppId = maasAppId }
                }
            };

            // Mock de sesión terminada
            var endedSession = new MTParkingEndedSession
            {
                SessionId = sessionId,
                MaasAppId = maasAppId,
                AmountDue = 1000,
                AmountPaid = 500
            };

            // Mock de sesión de creación
            var createSession = new MTParkingEndedSession
            {
                SessionId = sessionId,
                ActualStart = DateTime.Now.AddHours(-2)
            };

            // Mock del repositorio
            _mockRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<MTParkingEndedSession, bool>>>()))
                    .ReturnsAsync((Expression<Func<MTParkingEndedSession, bool>> predicate) =>
                    {
                        // Simular búsqueda por maasAppId
                        if (endedSession.MaasAppId == maasAppId)
                            return endedSession;
                        return null;
                    });

            // Mock del mapper
            var mappedResponse = new RetrieveSessionInfoResponse
            {
                sessionId = sessionId,
                totalAmount = 500, // AmountDue - AmountPaid
                amountBase = 475,  // Con cálculo de comisión
                commission = 25
            };

            _mockMapper.Setup(m => m.Map<RetrieveSessionInfoResponse>(endedSession))
                      .Returns(mappedResponse);

            // Act
            var result = await _business.RetrieveSessionInfoBusinessAsync(request);

            // Assert
            Assert.Equal(200, result.httpCode);
            Assert.True(result.statusRequest);
            Assert.Equal("Success", result.moreInformation);
            Assert.NotNull(result.data);
            Assert.Single(result.data);
            Assert.Equal(sessionId, result.data[0].sessionId);
        }

        // ==============================================
        // TEST 4: Sesión NO encontrada
        // ==============================================
        [Fact]
        public async Task RetrieveSessionInfoBusinessAsync_ReturnsNotFound_WhenSessionNotFound()
        {
            // Arrange
            var request = new RetrieveSessionInfoRequestDto
            {
                data = new List<SessionInfoRequest>
                {
                    new SessionInfoRequest { maasAppId = "NOT-FOUND" }
                }
            };

            // Mock: repositorio retorna null
            _mockRepo.Setup(r => r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<MTParkingEndedSession, bool>>>()))
                    .ReturnsAsync((MTParkingEndedSession)null);

            // Act
            var result = await _business.RetrieveSessionInfoBusinessAsync(request);

            // Assert
            Assert.Equal(200, result.httpCode); // ¡Cuidado! Retorna 200 aunque no encontró
            Assert.True(result.statusRequest);
            Assert.Equal("Success", result.moreInformation);
            Assert.NotNull(result.data);
            Assert.Single(result.data);
            Assert.Equal(404, result.data[0].details.code); // Pero el detalle tiene code 404
        }

        // ==============================================
        // TEST 5: Sesión encontrada por maasAppIdParent
        // ==============================================
        [Fact]
        public async Task RetrieveSessionInfoBusinessAsync_FindsSession_ByMaasAppIdParent_WhenMainNotFound()
        {
            // Arrange
            var maasAppId = "APP-001";
            var maasAppIdParent = "PARENT-001";
            var sessionId = "SESSION-001";

            var request = new RetrieveSessionInfoRequestDto
            {
                data = new List<SessionInfoRequest>
        {
            new SessionInfoRequest
            {
                maasAppId = maasAppId,
                maasAppIdParent = maasAppIdParent
            }
        }
            };

            // Mock de sesión terminada (encontrada por parent)
            var endedSession = new MTParkingEndedSession
            {
                SessionId = sessionId,
                MaasAppId = maasAppIdParent, // ¡Importante! Esta sesión tiene el maasAppId del parent
                AmountDue = 1000,
                AmountPaid = 500,
                ActualStart = DateTime.Now.AddHours(-2)
            };

            // Mock de sesión de creación
            var createSession = new MTParkingEndedSession
            {
                SessionId = sessionId,
                ActualStart = DateTime.Now.AddHours(-3)
            };

            // Configurar mock SECUENCIAL para las diferentes llamadas
            var setupSequence = _mockRepo.SetupSequence(r =>
                r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<MTParkingEndedSession, bool>>>()));

            // 1. Primera llamada: GetMTParkingEndedSessions busca por maasAppId (no encuentra)
            setupSequence.ReturnsAsync((MTParkingEndedSession)null);

            // 2. Segunda llamada: GetMTParkingEndedSessions busca por maasAppIdParent (encuentra)
            setupSequence.ReturnsAsync(endedSession);

            // 3. Tercera llamada: GetMTParkingCreateSessions busca por sessionId
            setupSequence.ReturnsAsync(createSession);

            // Mock del mapper
            var mappedResponse = new RetrieveSessionInfoResponse
            {
                sessionId = sessionId,
                createDate = Convert.ToDateTime(endedSession.ActualStart),
                totalAmount = 500, // AmountDue - AmountPaid (1000 - 500)
                amountBase = 425,  // Después de calcular comisión
                commission = 75,
                details = new Details
                {
                    maasAppId = maasAppId,
                    maasAppIdParent = maasAppIdParent,
                    code = 200
                }
            };

            _mockMapper.Setup(m => m.Map<RetrieveSessionInfoResponse>(endedSession))
                      .Returns(mappedResponse);

            // Act
            var result = await _business.RetrieveSessionInfoBusinessAsync(request);

            // Assert
            Assert.Equal(200, result.httpCode);
            Assert.True(result.statusRequest);
            Assert.Equal("Success", result.moreInformation);
            Assert.NotNull(result.data);
            Assert.Single(result.data);

            var sessionResponse = result.data[0];
            Assert.NotNull(sessionResponse);
            Assert.Equal(sessionId, sessionResponse.sessionId); // ¡Esta era la línea que fallaba!
            Assert.Equal(200, sessionResponse.details.code);
            Assert.Equal(maasAppId, sessionResponse.details.maasAppId);
            Assert.Equal(maasAppIdParent, sessionResponse.details.maasAppIdParent);
        }

        // ==============================================
        // TEST 6: Múltiples items en data
        // ==============================================
        [Fact]
        public async Task RetrieveSessionInfoBusinessAsync_ProcessesMultipleItems()
        {
            // Arrange
            var request = new RetrieveSessionInfoRequestDto
            {
                data = new List<SessionInfoRequest>
        {
            new SessionInfoRequest { maasAppId = "APP-001" }, // Encontrado
            new SessionInfoRequest { maasAppId = "APP-002" }, // No encontrado
            new SessionInfoRequest { maasAppId = "APP-003" }  // Encontrado
        }
            };

            // Configurar SetupSequence para manejar múltiples llamadas
            var setupSequence = _mockRepo.SetupSequence(r =>
                r.GetFirstOrDefaultAsync(It.IsAny<Expression<Func<MTParkingEndedSession, bool>>>()));

            // Sesión 1: APP-001 (encontrada)
            var session1 = new MTParkingEndedSession
            {
                SessionId = "SESSION-001",
                MaasAppId = "APP-001",
                AmountDue = 1000,
                AmountPaid = 500,
                ActualStart = DateTime.Now.AddHours(-2)
            };

            // Sesión de creación para APP-001
            var createSession1 = new MTParkingEndedSession
            {
                SessionId = "SESSION-001",
                ActualStart = DateTime.Now.AddHours(-3)
            };

            // Sesión 3: APP-003 (encontrada)
            var session3 = new MTParkingEndedSession
            {
                SessionId = "SESSION-003",
                MaasAppId = "APP-003",
                AmountDue = 1500,
                AmountPaid = 300,
                ActualStart = DateTime.Now.AddHours(-1)
            };

            // Sesión de creación para APP-003
            var createSession3 = new MTParkingEndedSession
            {
                SessionId = "SESSION-003",
                ActualStart = DateTime.Now.AddHours(-4)
            };

            // Secuencia de llamadas:
            // 1. Busca APP-001 (encontrada)
            setupSequence.ReturnsAsync(session1);
            // 2. Busca APP-002 (no encontrada)
            setupSequence.ReturnsAsync((MTParkingEndedSession)null);
            // 3. Busca APP-003 (encontrada)
            setupSequence.ReturnsAsync(session3);
            // 4. GetMTParkingCreateSessions para SESSION-001
            setupSequence.ReturnsAsync(createSession1);
            // 5. GetMTParkingCreateSessions para SESSION-003
            setupSequence.ReturnsAsync(createSession3);

            // Mock del mapper
            _mockMapper.Setup(m => m.Map<RetrieveSessionInfoResponse>(It.IsAny<MTParkingEndedSession>()))
                      .Returns<MTParkingEndedSession>(s =>
                      {
                          // Solo mapear sesiones encontradas (no nulas)
                          if (s != null)
                          {
                              return new RetrieveSessionInfoResponse
                              {
                                  sessionId = s.SessionId,
                                  createDate =Convert.ToDateTime( s.ActualStart),
                                  totalAmount = s.AmountDue - s.AmountPaid,
                                  // amountBase y commission se calculan en CalcularComision
                                  details = new Details { code = 200 }
                              };
                          }
                          return null;
                      });

            // Act
            var result = await _business.RetrieveSessionInfoBusinessAsync(request);

            // Assert
            Assert.Equal(200, result.httpCode);
            Assert.True(result.statusRequest);
            Assert.Equal("Success", result.moreInformation);
            Assert.Equal(3, result.data.Count);

            // Verificar que tenemos 2 encontrados y 1 no encontrado
            var foundSessions = result.data.Where(d => d.details.code == 200).ToList();
            var notFoundSessions = result.data.Where(d => d.details.code == 404).ToList();

            Assert.Equal(2, foundSessions.Count);
            Assert.Single(notFoundSessions);

            // Verificar sesiones encontradas
            Assert.Contains(foundSessions, s => s.sessionId == "SESSION-001");
            Assert.Contains(foundSessions, s => s.sessionId == "SESSION-003");

            // Verificar que las sesiones encontradas tienen valores calculados
            foreach (var session in foundSessions)
            {
                Assert.True(session.totalAmount > 0); // Debe ser mayor que 0
                Assert.True(session.amountBase > 0); // Debe tener valor base calculado
                Assert.True(session.commission >= 0); // Comisión puede ser 0 o mayor
            }
        }

        // Helper para extraer maasAppId del predicate (simplificado)
        private string ExtractMaasAppIdFromPredicate(Expression<Func<MTParkingEndedSession, bool>> predicate)
        {
            // Esto es una simplificación para el test
            // En realidad necesitarías analizar el expression tree
            return "APP-001"; // Para simplificar
        }
    }
}